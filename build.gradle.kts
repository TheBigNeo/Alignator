import com.jetbrains.plugin.structure.base.utils.isFile
import groovy.ant.FileNameFinder
import org.apache.tools.ant.taskdefs.condition.Os
import org.jetbrains.intellij.platform.gradle.Constants
import org.jetbrains.intellij.platform.gradle.tasks.PrepareSandboxTask
import org.jetbrains.kotlin.gradle.dsl.JvmTarget
import java.io.ByteArrayOutputStream
import javax.inject.Inject
import org.gradle.process.ExecOperations

plugins {
    id("java")
    alias(libs.plugins.kotlinJvm)
    id("org.jetbrains.intellij.platform") version "2.20.1"     // See https://github.com/JetBrains/intellij-platform-gradle-plugin/releases
    id("me.filippov.gradle.jvm.wrapper") version "0.17.0"
}

val isWindows = Os.isFamily(Os.FAMILY_WINDOWS)
extra["isWindows"] = isWindows

val DotnetSolution = providers.gradleProperty("DotnetSolution").get()
val BuildConfiguration = providers.gradleProperty("BuildConfiguration").get()
val ProductVersion = providers.gradleProperty("ProductVersion").get()
val DotnetPluginId = providers.gradleProperty("DotnetPluginId").get()
val RiderPluginId = providers.gradleProperty("RiderPluginId").get()
val PublishToken = providers.gradleProperty("PublishToken").get()

abstract class ExecOperationsHolder {
    @get:Inject
    abstract val execOperations: ExecOperations
}

val execOps: ExecOperations = objects.newInstance(ExecOperationsHolder::class.java).execOperations

// Holder for the MSBuild executable/args resolved by setBuildTool.
// (Reading task.extra at execution time is deprecated and will fail in Gradle 10.)
val buildTool = mutableMapOf<String, Any?>()

allprojects {
    repositories {
        maven { setUrl("https://cache-redirector.jetbrains.com/maven-central") }
    }
}

repositories {
    intellijPlatform {
        defaultRepositories()
        jetbrainsRuntime()
    }
}

tasks.wrapper {
    gradleVersion = "9.9.4"
    distributionType = Wrapper.DistributionType.ALL
    distributionUrl = "https://cache-redirector.jetbrains.com/services.gradle.org/distributions/gradle-${gradleVersion}-all.zip"
}

// Pin the JVM that gradlew/gradlew.bat bootstrap to JDK 17 (see prerequisites in AGENTS.md);
// jvm-wrapper plugin 0.17.0 defaults to JDK 25.
jvmWrapper {
    windowsX64JvmUrl.set("https://download.oracle.com/java/17/archive/jdk-17.0.3.1_windows-x64_bin.zip")
    windowsX64JvmSha256.set("873d600f4f26a285f40446dfa612843e2442325cfe0976cefbf0f02299c462b2")
    // No aarch64 Windows build of JDK 17 exists; the x64 build runs via emulation on Windows 11 ARM.
    windowsAarch64JvmUrl.set("https://download.oracle.com/java/17/archive/jdk-17.0.3.1_windows-x64_bin.zip")
    windowsAarch64JvmSha256.set("873d600f4f26a285f40446dfa612843e2442325cfe0976cefbf0f02299c462b2")
    linuxX64JvmUrl.set("https://download.oracle.com/java/17/archive/jdk-17.0.3.1_linux-x64_bin.tar.gz")
    linuxX64JvmSha256.set("11b4465229b77fa84416a14b5e7023b6d2cf03cda5eb1557d57aea0247fff643")
    linuxAarch64JvmUrl.set("https://download.oracle.com/java/17/archive/jdk-17.0.3.1_linux-aarch64_bin.tar.gz")
    linuxAarch64JvmSha256.set("f3d77453013e76cb92ef7eef95be6272a0f9bfab2f650e75e1bcfa128bda1998")
    macX64JvmUrl.set("https://download.oracle.com/java/17/archive/jdk-17.0.3.1_macos-x64_bin.tar.gz")
    macX64JvmSha256.set("4e774c6ebf4c7f3a8511513fa341e5d73c1d27c6e8f1131d0916bf3f2bd3e773")
    macAarch64JvmUrl.set("https://download.oracle.com/java/17/archive/jdk-17.0.3.1_macos-aarch64_bin.tar.gz")
    macAarch64JvmSha256.set("241a6ad1ddea0480e7fc6cb2813011b796aa91033d5787857dd16177fa175ea9")
}

// Use a distinctive version for local runIde builds so they are easily distinguishable
// from installed/released versions in the plugin list.
val isRunIde = gradle.startParameter.taskNames.any { it.contains("runIde", ignoreCase = true) }
version = if (isRunIde) "2099.9.9" else extra["PluginVersion"] as String

intellijPlatform {
    // All settings live in the .NET backend,
    // so the frontend searchable-options scan always produces an empty jar; skip it to speed up the build.
    // Verified: enabling this changes nothing — the task only scans the frontend
    // JAR for SearchableConfigurables, and plugin.xml declares none. Backend settings are not
    // indexed by this task (known platform limitation for Rider backend settings search).
    buildSearchableOptions = false
}

sourceSets {
    main {
        java.srcDir("src/rider/main/java")
        kotlin.srcDir("src/rider/main/kotlin")
        resources.srcDir("src/rider/main/resources")
    }
}

tasks.compileKotlin {
    compilerOptions { jvmTarget.set(JvmTarget.JVM_17) }
}

val setBuildTool = tasks.register("setBuildTool") {
    doLast {
        buildTool["executable"] = "dotnet"
        var args = mutableListOf("msbuild")

        if (isWindows) {
            val stdout = ByteArrayOutputStream()
            execOps.exec {
                executable("${rootDir}\\tools\\vswhere.exe")
                args("-latest", "-property", "installationPath", "-products", "*")
                standardOutput = stdout
                workingDir(rootDir)
            }

            val directory = stdout.toString().trim()
            if (directory.isNotEmpty()) {
                val files = FileNameFinder().getFileNames("${directory}\\MSBuild", "**/MSBuild.exe")
                buildTool["executable"] = files.get(0)
                args = mutableListOf("/v:minimal")
            }
        }

        args.add("${DotnetSolution}")
        args.add("/p:Configuration=${BuildConfiguration}")
        args.add("/p:HostFullIdentifier=")
        buildTool["args"] = args
    }
}

val compileDotNet = tasks.register("compileDotNet") {
    dependsOn(setBuildTool)
    doLast {
        val executable = buildTool["executable"] as String
        @Suppress("UNCHECKED_CAST")
        val arguments = (buildTool["args"] as List<String>).toMutableList()
        arguments.add("/t:Restore;Rebuild")
        execOps.exec {
            executable(executable)
            args(arguments)
            workingDir(rootDir)
        }
    }
}

val testDotNet = tasks.register("testDotNet") {
    doLast {
        val testArgs = mutableListOf("test", "${DotnetSolution}")
        // The GitHubActions logger prints a warning when not running on GitHub Actions
        if (System.getenv("GITHUB_ACTIONS") == "true") {
            testArgs.add("--logger")
            testArgs.add("GitHubActions")
        }
        execOps.exec {
            executable("dotnet")
            args(testArgs)
            workingDir(rootDir)
        }
    }
}

tasks.buildPlugin {
    // The doLast block copies the ZIP to output/ and packs the NuGet package.
    // Without this, Gradle marks the task UP-TO-DATE on repeated builds and
    // skips doLast entirely — leaving output/ empty.
    outputs.upToDateWhen { false }

    doLast {
        copy {
            from("${layout.buildDirectory.get()}/distributions/${rootProject.name}-${version}.zip")
            into("${rootDir}/output")
        }

        // TODO: See also org.jetbrains.changelog: https://github.com/JetBrains/gradle-changelog-plugin
        val changelogText = file("${rootDir}/CHANGELOG.md").readText()
        val changelogMatches = Regex("(?s)(-.+?)(?=##|$)").findAll(changelogText)
        val changeNotes = changelogMatches.map {
            it.groups[1]!!.value.replace("(?s)- ".toRegex(), "\u2022 ").replace("`", "").replace(",", "%2C").replace(";", "%3B")
        }.take(1).joinToString()

        val executable = buildTool["executable"] as String
        @Suppress("UNCHECKED_CAST")
        val arguments = (buildTool["args"] as List<String>).toMutableList()
        arguments.add("/t:Pack")
        arguments.add("/p:PackageOutputPath=${rootDir}/output")
        arguments.add("/p:PackageReleaseNotes=${changeNotes}")
        arguments.add("/p:PackageVersion=${version}")
        execOps.exec {
            executable(executable)
            args(arguments)
            workingDir(rootDir)
        }
    }
}

dependencies {
    intellijPlatform {
        rider(ProductVersion)
        jetbrainsRuntime()

        // TODO: add plugins
        // bundledPlugin("uml")
        // bundledPlugin("com.jetbrains.ChooseRuntime:1.0.9")
    }
}

tasks.runIde {
    // Match Rider's default heap size of 1.5Gb (default for runIde is 512Mb)
    maxHeapSize = "1500m"
}

tasks.patchPluginXml {
    // Don't cap compatibility at the current IDE version — otherwise every new Rider
    // release flags the plugin as incompatible and forces an update + restart.
    untilBuild.set(null)
    // TODO: See also org.jetbrains.changelog: https://github.com/JetBrains/gradle-changelog-plugin
    val changelogText = file("${rootDir}/CHANGELOG.md").readText()
    val changelogMatches = Regex("(?s)(-.+?)(?=##|\$)").findAll(changelogText)

    changeNotes.set(changelogMatches.map {
        it.groups[1]!!.value.replace("(?s)\r?\n".toRegex(), "<br />\n")
    }.take(1).joinToString())
}

// IPGP 2.x creates one sandbox task per run configuration (prepareSandbox_runIde, ...)
// with separate sandbox dirs (plugins_runIde, ...); configure all of them so the
// .NET backend lands in every sandbox.
tasks.withType<PrepareSandboxTask>().configureEach {
    dependsOn(compileDotNet)

    val outputFolder = "${rootDir}/src/dotnet/${DotnetPluginId}/bin/${DotnetPluginId}.Rider/${BuildConfiguration}"
    val dllFiles = listOf(
            "$outputFolder/${DotnetPluginId}.dll",
            "$outputFolder/${DotnetPluginId}.pdb",

            // TODO: add additional assemblies
    )

    dllFiles.forEach({ f ->
        val file = file(f)
        from(file, { into("${rootProject.name}/dotnet") })
    })

    doLast {
        dllFiles.forEach({ f ->
            val file = file(f)
            if (!file.exists()) throw RuntimeException("File ${file} does not exist")
        })
    }
}

tasks.publishPlugin {
    dependsOn(testDotNet)
    dependsOn(tasks.buildPlugin)
    token.set("${PublishToken}")

    doLast {
        execOps.exec {
            executable("dotnet")
            args("nuget","push","output/${DotnetPluginId}.${version}.nupkg","--api-key","${PublishToken}","--source","https://plugins.jetbrains.com")
            workingDir(rootDir)
        }
    }
}

val riderModel = configurations.create("riderModel") {
    isCanBeConsumed = true
    isCanBeResolved = false
}

artifacts {
    add(riderModel.name, provider {
        intellijPlatform.platformPath.resolve("lib/rd/rider-model.jar").also {
            check(it.isFile) {
                "rider-model.jar is not found at $riderModel"
            }
        }
    }) {
        builtBy(Constants.Tasks.INITIALIZE_INTELLIJ_PLATFORM_PLUGIN)
    }
}

# Alignator Settings

Every Alignator setting: .editorconfig key, type, default and settings-UI text.

The tagged sections of this file are generated from the code and verified byte-identical by
`DocsFreshnessTest` (regenerate with `ALIGNATOR_REGENERATE_DOCS=1`) — do not edit them by hand.

<!-- alignator:settings-table -->

| .editorconfig                                                        | Type                    | Default       | Settings UI text                                     |
|---------------------------------------------------------------------|-------------------------|---------------|------------------------------------------------------|
| `int_align_invocations`                                             | `bool`                  | `false`       | Align invocations                                    |
| `csharp_alignator_align_arguments_named`                            | `bool`                  | `false`       | Align argument names                                 |
| `csharp_alignator_align_attribute_arguments`                        | `AlignPosition`         | `DoNotChange` | Align arguments in attribute                         |
| `csharp_alignator_align_attribute_arguments_closing_paren`          | `bool`                  | `false`       | Align closing parenthesis in attribute               |
| `csharp_alignator_align_attribute_arguments_first`                  | `FirstArgumentPosition` | `DoNotChange` | Align first argument in attribute                    |
| `csharp_alignator_align_collection_initializer_closing_braces`      | `bool`                  | `false`       | Align closing braces in collection initializer       |
| `csharp_alignator_align_collection_initializer_key_values`          | `AlignPosition`         | `DoNotChange` | Align key-values in collection initializer           |
| `csharp_alignator_align_constructor_arguments`                      | `AlignPosition`         | `DoNotChange` | Align arguments in constructor                       |
| `csharp_alignator_align_constructor_arguments_first`                | `FirstArgumentPosition` | `DoNotChange` | Align first argument in constructor                  |
| `csharp_alignator_align_function_arguments`                         | `AlignPosition`         | `DoNotChange` | Align argument in function                           |
| `csharp_alignator_align_function_arguments_closing_paren`           | `bool`                  | `false`       | Align closing parenthesis in function                |
| `csharp_alignator_align_function_arguments_first`                   | `FirstArgumentPosition` | `DoNotChange` | Align first argument in function                     |
| `csharp_alignator_align_object_initializer_assignments`             | `bool`                  | `false`       | Align assignments in object initializer              |
| `csharp_alignator_align_object_initializer_closing_braces`          | `bool`                  | `false`       | Align closing braces in object initializer           |
| `csharp_alignator_align_object_initializer_opening_braces`          | `OpeningBracePosition`  | `DoNotChange` | Align opening braces in object initializer           |
| `csharp_alignator_align_object_initializer_opening_braces_declared` | `bool`                  | `false`       | Align opening braces in declared object initializers |
| `csharp_alignator_align_properties_with_attributes`                 | `bool`                  | `false`       | Align properties with attributes                     |
| `csharp_alignator_align_with_expression_assignments`                | `bool`                  | `false`       | Align assignments in with expression                 |

<!-- /alignator:settings-table -->

## .editorconfig

Ready-to-paste blocks for `.editorconfig`.

### Defaults

<!-- alignator:editorconfig-block -->

```ini
[*.cs]
# Built-in switch: required for every Alignator alignment
int_align_invocations                                             = false

csharp_alignator_align_arguments_named                            = false
csharp_alignator_align_attribute_arguments                        = do_not_change
csharp_alignator_align_attribute_arguments_closing_paren          = false
csharp_alignator_align_attribute_arguments_first                  = do_not_change
csharp_alignator_align_collection_initializer_closing_braces      = false
csharp_alignator_align_collection_initializer_key_values          = do_not_change
csharp_alignator_align_constructor_arguments                      = do_not_change
csharp_alignator_align_constructor_arguments_first                = do_not_change
csharp_alignator_align_function_arguments                         = do_not_change
csharp_alignator_align_function_arguments_closing_paren           = false
csharp_alignator_align_function_arguments_first                   = do_not_change
csharp_alignator_align_object_initializer_assignments             = false
csharp_alignator_align_object_initializer_closing_braces          = false
csharp_alignator_align_object_initializer_opening_braces          = do_not_change
csharp_alignator_align_object_initializer_opening_braces_declared = false
csharp_alignator_align_properties_with_attributes                 = false
csharp_alignator_align_with_expression_assignments                = false
```

<!-- /alignator:editorconfig-block -->

### Recommended

<!-- alignator:editorconfig-recommended -->

```ini
[*.cs]
# Built-in switch: required for every Alignator alignment
int_align_invocations                                    = true

csharp_alignator_align_constructor_arguments             = space_after_comma
csharp_alignator_align_function_arguments                = space_after_comma
csharp_alignator_align_collection_initializer_key_values = space_after_comma
csharp_alignator_align_object_initializer_assignments    = true
csharp_alignator_align_object_initializer_closing_braces = true
csharp_alignator_align_object_initializer_opening_braces = space_after_brace
csharp_alignator_align_properties_with_attributes        = true
csharp_alignator_align_with_expression_assignments       = true
```

<!-- /alignator:editorconfig-recommended -->

### Everything enabled

<!-- alignator:editorconfig-all -->

```ini
[*.cs]
# Built-in switch: required for every Alignator alignment
int_align_invocations                                             = true

csharp_alignator_align_arguments_named                            = true
csharp_alignator_align_attribute_arguments                        = space_after_comma
csharp_alignator_align_attribute_arguments_closing_paren          = true
csharp_alignator_align_attribute_arguments_first                  = space_after_parenthese
csharp_alignator_align_collection_initializer_closing_braces      = true
csharp_alignator_align_collection_initializer_key_values          = space_after_comma
csharp_alignator_align_constructor_arguments                      = space_after_comma
csharp_alignator_align_constructor_arguments_first                = space_after_parenthese
csharp_alignator_align_function_arguments                         = space_after_comma
csharp_alignator_align_function_arguments_closing_paren           = true
csharp_alignator_align_function_arguments_first                   = space_after_parenthese
csharp_alignator_align_object_initializer_assignments             = true
csharp_alignator_align_object_initializer_closing_braces          = true
csharp_alignator_align_object_initializer_opening_braces          = space_after_brace
csharp_alignator_align_object_initializer_opening_braces_declared = true
csharp_alignator_align_properties_with_attributes                 = true
csharp_alignator_align_with_expression_assignments                = true
```

<!-- /alignator:editorconfig-all -->

## Valid values

### `AlignPosition` settings

- `do_not_change`
- `space_before_comma`
- `space_after_comma`

### `bool` settings

- `false`
- `true`

### `FirstArgumentPosition` settings

- `do_not_change`
- `space_before_parenthese`
- `space_after_parenthese`

### `OpeningBracePosition` setting

- `do_not_change`
- `space_before_brace`
- `space_after_brace`

Examples for every setting and every value: [Examples.md](Examples.md).

# Aventra.TaskTracker

All C# projects, including tests, must inherit these settings from the root `Directory.Build.props`:

- Target .NET 8 (`net8.0`).
- Disable implicit usings. Write explicit using directives.
- Disable nullable reference types.

Remove template-generated overrides of these properties when adding projects.

Use block-scoped namespaces for all C# namespace declarations, including tests.

Prefer explicit types over `var` for local variables, including `out` and `foreach` declarations.

Use the `Async` suffix for asynchronous methods, including interface declarations.

## C# member order

1. Properties
2. Fields
3. Constructors
4. Methods

## C# member spacing

Keep consecutive properties and consecutive fields on adjacent lines. If either declaration has attributes, separate the declarations with one blank line. Keep attributes directly above their declaration.

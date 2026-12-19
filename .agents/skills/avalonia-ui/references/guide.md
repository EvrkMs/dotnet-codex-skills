# avalonia-ui

## Decision procedure

In a DataTemplate set the item type, not the parent view model. Check namescope and ancestor references before changing types. Use compiled bindings on known paths. Isolate reflection to genuinely dynamic data and test trimmed output. Inspect resources in theme variants and selectors on template parts. A local value can mask a style. Compare logical ancestry for resources and visual descendants for generated parts.

## Evidence

Verify initial value, change, reset, replacement of DataContext and template reapplication. Introduce a misspelled compiled path and require a build failure before restoring it.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

---
name: avalonia-ui
description: Implement or debug Avalonia AXAML controls, styles, themes, templates and binding paths. Exclude app composition, accessibility reviews and performance measurements.
---
# avalonia-ui

Trace the failing property from its effective DataContext and x:DataType through binding mode and notification to target value. Distinguish styled property priority from a missing notification.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Verify initial value, change, reset, replacement of DataContext and template reapplication. Introduce a misspelled compiled path and require a build failure before restoring it.

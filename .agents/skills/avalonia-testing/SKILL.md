---
name: avalonia-testing
description: Author and review Avalonia UI tests using Headless, input simulation, visual regression or native window automation. Exclude plain .NET tests and implementing production fixes.
---
# avalonia-testing

Select plain unit tests for view models without framework dependencies. Choose Headless for control and dispatcher behavior, Skia for pixel tests and native runners for platform integration.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Make one negative control fail and restore the expected behavior. Distinguish focus property from actual keyboard input and screen reader behavior. Report exactly which platform paths ran.

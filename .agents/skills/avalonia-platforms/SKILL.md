---
name: avalonia-platforms
description: Adapt Avalonia runtime behavior to Windows, macOS, Linux X11 or Wayland, Android, iOS and browser hosts. Exclude packaging and release automation.
---
# avalonia-platforms

Record Avalonia version, exact OS, CPU, display server, host lifetime and available capabilities. Verify the support tier for that combination.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Report separately cross-compile, emulator, virtual display and physical device. Exercise unavailable permission and cancellation, then successful retry. Never generalize from a Linux build to other targets.

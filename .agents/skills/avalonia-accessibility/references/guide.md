# avalonia-accessibility

## Decision procedure

Give icon-only controls an accessible name. Inspect the automation tree, not only the visual tree. For custom controls implement the relevant peer patterns and property change notifications. Return focus to the invoker after dismissal or to a valid successor. Keep focus visible under scaling and alternate themes. Avoid announcing duplicate validation messages.

## Evidence

Test Tab, reverse traversal, activation and dismissal without a pointer. Check actual announcements with the platform reader. Report programmatic name and focus assertions separately from assistive technology coverage.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

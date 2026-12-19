---
name: avalonia-accessibility
description: Audit or implement Avalonia keyboard navigation, automation peers, accessible names, screen reader behavior and focus management. Exclude web WCAG work.
---
# avalonia-accessibility

Start with a user task. Record role, name, state, supported action and expected focus order on the target OS. Prefer built-in controls with existing peers.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Test Tab, reverse traversal, activation and dismissal without a pointer. Check actual announcements with the platform reader. Report programmatic name and focus assertions separately from assistive technology coverage.

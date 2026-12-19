---
name: avalonia-architecture
description: Design Avalonia MVVM composition, DI scopes, commands, navigation and lifetime across windows and single-view hosts. Exclude general backend architecture.
---
# avalonia-architecture

Identify the composition root and assign one owner to each view, view model, subscription and navigation scope. Model window close, back navigation and session replacement.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Walk open, back, reopen, second window and logout. Confirm a fresh scope and release of the previous owner. Check CanExecute transitions and duplicate command suppression.

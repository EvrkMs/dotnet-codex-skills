# avalonia-architecture

## Decision procedure

Pattern-match ApplicationLifetime. Build a Window for IClassicDesktopStyleApplicationLifetime or a root Control for ISingleViewApplicationLifetime. Handle designer and null lifetime deliberately. Keep dialogs behind host operations and resolve the current owner at invocation. Inject factories for per-screen state. Dispose owned scopes on removal, not on temporary visual detachment. Bind commands to explicit busy, cancellation and error states.

## Evidence

Walk open, back, reopen, second window and logout. Confirm a fresh scope and release of the previous owner. Check CanExecute transitions and duplicate command suppression.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

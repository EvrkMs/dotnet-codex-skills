# avalonia-testing

## Decision procedure

Use the existing test framework integration to isolate Application and dispatcher state. Mount the actual view, set DataContext and show the host. Control asynchronous completions with gates. Drain pending UI work only on its dispatcher. For images enable real drawing and pin renderer, font files, DPI, culture and theme. Close all windows and detach handlers even on failure.

## Evidence

Make one negative control fail and restore the expected behavior. Distinguish focus property from actual keyboard input and screen reader behavior. Report exactly which platform paths ran.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

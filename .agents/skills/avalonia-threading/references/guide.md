# avalonia-threading

## Decision procedure

Capture a generation on UI before loading. Cancel on replacement, then compare the generation inside the dispatched callback immediately before applying. Invalidate before cancel because callbacks may run inline. Use InvokeAsync when caller needs completion or exceptions. Post queues work without a completion contract. Never block the dispatcher waiting for work that needs it. Keep async void at event boundaries and handle failures there.

## Evidence

Gate A, complete B, then release A despite cancellation. Assert B stays visible after draining UI work. Repeat after close. VerifyAccess should reject a worker and succeed inside the UI callback.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

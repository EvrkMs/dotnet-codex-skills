# avalonia-performance

## Decision procedure

Count realized containers after layout and scroll. Ensure finite viewport constraints before blaming the panel. Trace MeasureOverride and ArrangeOverride separately. Compare the same updates for compiled and reflection bindings, verify target changes. For native pixels count row stride times height across owned surfaces. Dispose deterministically. Record live heap, allocation rate, RSS and GPU counters separately. Never infer GPU bytes from RSS.

## Evidence

Save raw repetitions, spread, checksums and retained paths. Reopen after cleanup and check a stable live baseline. Headless focus tests cannot prove frame rate. Mark software rasterization, Xvfb and physical GPU distinctly.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

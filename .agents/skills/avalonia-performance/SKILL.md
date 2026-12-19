---
name: avalonia-performance
description: Measure Avalonia frame cost, layout, virtualization, Skia native memory, binding allocations and UI retention. Exclude isolated CLR lowering and build size comparisons.
---
# avalonia-performance

Pin RID, display backend, renderer, DPI, data and build. Separate notification, layout, draw, encode and presentation cost. Compare one variable per run.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Save raw repetitions, spread, checksums and retained paths. Reopen after cleanup and check a stable live baseline. Headless focus tests cannot prove frame rate. Mark software rasterization, Xvfb and physical GPU distinctly.

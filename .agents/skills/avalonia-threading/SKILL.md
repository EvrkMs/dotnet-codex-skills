---
name: avalonia-threading
description: Resolve Avalonia UI dispatcher affinity, async command ordering, cancellation and stale completions. Exclude plain .NET synchronization and test-only tasks.
---
# avalonia-threading

Locate the owning UI dispatcher and identify every continuation touching controls or bound state. Separate thread affinity from relevance of the result.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Gate A, complete B, then release A despite cancellation. Assert B stays visible after draining UI work. Repeat after close. VerifyAccess should reject a worker and succeed inside the UI callback.

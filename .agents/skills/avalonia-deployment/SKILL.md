---
name: avalonia-deployment
description: Publish Avalonia artifacts, compare Native AOT versus JIT startup and size, check trimming, RID assets, installers and rollback. Exclude MSBuild import failures and CI trust policy.
---
# avalonia-deployment

Inventory SDK, workload, target framework, RID, native libraries and distribution channel. Keep publish variants isolated. Separate cross-publish from native execution.

Select only the requested outcome. See [procedure](references/guide.md).
- Explain the mechanism with one concrete path and distinguish public API from version-specific behavior.
- Implement using the project's pinned packages and existing host conventions. Preserve unrelated work.
- Review by tracing evidence to a user-visible failure. Give location, consequence and smallest fix.
- Measure in Release against a controlled baseline. Record inputs, actual target and limitations.

Report debug symbol policy, bytes on disk, time to the same usable control, process RSS and repeated fresh launches. A successful build alone cannot certify a signed package or store installation.

# avalonia-deployment

## Decision procedure

Publish self-contained Release with PublishAot false and true for a supported RID. Audit trimming warnings at the call site. Prefer typed bindings and explicit registrations. Smoke-test dynamic templates and serialization from the published directory. Check platform packaging requirements, identity, version upgrade, rollback and user data preservation. Keep signing keys outside artifacts.

## Evidence

Report debug symbol policy, bytes on disk, time to the same usable control, process RSS and repeated fresh launches. A successful build alone cannot certify a signed package or store installation.

Record SDK, Avalonia package version, build mode, target and actual execution environment. Treat missing platform coverage as untested.

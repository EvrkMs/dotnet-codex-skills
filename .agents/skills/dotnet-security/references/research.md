# Defensive review of multi-tenant .NET services

## Separate evidence of identity from authority

Identify the principal, validated authentication scheme, tenant binding, current license, permission, object and operation. An incoming resource ID identifies a candidate, not its owner. Derive tenant context from a validated session and confirmed membership. Account for direct calls and workers as well as HTTP. Do not use data from the request as an authorization outcome.

| Boundary | Positive control | Required negative control |
|---|---|---|
| Session | Valid unexpired ticket for A | Expired, revoked or stale ticket cannot regain access through a cached decision |
| License and RBAC | Module active, role grants operation | Independently remove module or operation. Verify no mutation |
| Resource | Own local ID | Same ID in another tenant, foreign-only ID, mismatched object in direct handler call |
| Cookie write | Correct origin policy and validated request token | Missing token and token belonging to another session fail before writes |
| Background job | Explicit tenant and delegated scope | Expired delegation and tenant change after enqueue |
| Logs | Correlation ID, coarse outcome, bounded tags | Synthetic secret marker never appears in logs, error responses or metrics |

## Decisions

- Distinguish missing identity from denied access. For JSON APIs check 401 and 403 with automatic redirects disabled. Look at endpoint metadata before changing cookie events. For intentionally hidden objects align unknown and foreign responses. A fallback policy does not automatically add requirements to an explicitly named policy.
- Test revocation by warming caches on two replicas, changing membership, and recording the last successful protected request against the agreed deadline. Test a stale replica and unavailable policy store. An infrastructure failure must not grant access. Avoid treating unavailable state as a successful empty result.
- Keep browser cookie authentication, CORS and CSRF separate. Explicitly establish antiforgery validation for state-changing endpoints relying on automatically sent credentials. Check that the selected endpoint actually invokes it. Verify HTTPS, intended cookie scope and SameSite behavior in a browser. Do not treat a successful HttpClient request as browser evidence.
- Check tenant and resource restrictions at data access. For writes enforce current version and permissions at the consistency boundary. Read-only content cached for multiple users must not include user-specific data. Test cache warming in both tenant orders.
- Keep key material out of code and reports. Review access to persisted Data Protection keys and separation between environments. Use only synthetic secrets in tests. Check logs, telemetry exporters, build output and exception middleware. Verify actual resolved direct and transitive package versions against current advisories. Record date, affected version, applicability and retest. Never infer absence of known issues from a successful build.

## Evidence limits

WebProbe validates synthetic tickets, group and operation policy, scope and resource handling. It has no password login, persistent key ring, browser checks or revocation mechanism. The 16-case function in docs/lab is an independent truth table, not a proof of middleware behavior. For production require separate evidence per boundary above.

[Authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased) · [CSRF](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery) · [Data Protection](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview) · [NuGet audit](https://learn.microsoft.com/nuget/concepts/auditing-packages)

## Extended .NET security review — 2026-12-16

Baseline: C# 14, net10.0. Use the actual runtime patch, RID, deployment configuration and data classification when reviewing a system. Recheck current security advisories. This is a decision guide, not certification or a statement about an uninspected deployment.

### 1. Memory ownership, unsafe and native interop

**Start at the ownership boundary.** List producer, consumer, units, maximum length, lifetime, release function and error behavior. Follow transitive native dependencies and platform-specific runtime assets as well as application code. A project with AllowUnsafeBlocks disabled can still call libraries using native code or Unsafe APIs. Treat their presence as a review signal, not a confirmed flaw.

| Case | Default choice | Required evidence before accepting a lower-level alternative |
|---|---|---|
| Reading a subrange immediately | ReadOnlySpan and checked slicing | Validate both ends before slicing. Distinguish bytes, elements and UTF-16 units. Do not retain borrowed memory |
| Buffer across await | Owned memory or explicit lease | Prove lifetime through the last consumer, including cancellation. ReadOnlyMemory still aliases the owner |
| Temporary buffer | Ordinary array first. Use ArrayPool for measured churn | Track filled length separately from capacity. Return once in finally. Clear sensitive regions before return. No access after return |
| Small local scratch data | Bounded stackalloc only if necessary | Initialize before read, keep out of loops, avoid caller-controlled stack size. Bound multiplication with checked and an independent business maximum |
| Native function | Prefer a supported managed library. Otherwise use a reviewed LibraryImport declaration where supported | Compare the native header against calling convention, integer width, signedness, packing, bool representation, encoding, null terminator, length and return status on every RID |
| Native resource | SafeHandle with matching release operation | Record who owns it on success and each error path. Do not free borrowed pointers. Do not mix allocators |
| Retained callback or pointer | Prefer a copy or native-owned buffer with a defined lifetime | A fixed block pins only during its scope. GC.KeepAlive does not pin. Keep callbacks rooted until unregister and completion. Prevent exceptions escaping a native callback |
| Fast reinterpretation | Prefer BinaryPrimitives, explicit encoding and bounded reads | For MemoryMarshal, Unsafe and CollectionsMarshal require documented invariants, lifetime proof and tests for each supported architecture |

For P/Invoke resolve only trusted libraries with controlled search locations. Review permissions on deployment directories, library provenance, version, architecture and dependencies. Separate platform-specific bindings behind a small adapter. Test a known benign native fixture on each target architecture before claiming ABI compatibility. Without a real binding report this check as not applicable or unverified.

**Secret handling.** Minimize copies. Clear owned writable buffers with CryptographicOperations.ZeroMemory. This cannot erase immutable strings, prior copies, logs or dumps. Do not pool long-lived credentials. Keep diagnostic artifacts access-controlled and short-lived.

Local evidence: SecurityProbe checks an arithmetic overflow, insufficient destination and clearing an owned buffer. It does not execute unsafe code or exercise a native ABI. [Unsafe guidance](https://learn.microsoft.com/en-us/dotnet/standard/unsafe-code/best-practices) · [Native interop](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/best-practices).

### 2. Passwords, keys and authenticated encryption

| Purpose | Starting point | Do not substitute |
|---|---|---|
| Account passwords | A maintained versioned password hasher. For Identity use IPasswordHasher and its verification result. For a new independent scheme assess Argon2id | A fast digest, reversible encryption, hand-rolled salt concatenation |
| Opaque random session or reset secret | Framework token provider or RandomNumberGenerator plus server-side expiry, revocation and one-use semantics where required | Random.Shared, timestamps, human identifiers |
| Cookie and application-protected payload | ASP.NET Core Data Protection, distinct purposes and environment-specific key rings | A shared key folder across unrelated apps or an ephemeral key ring for persistent sessions |
| Sensitive stored field | Managed key service and versioned authenticated encryption envelope when confidentiality at this layer is required | Password hashing, encoding or encryption without integrity |
| Compare fixed-size secret authentication codes | CryptographicOperations.FixedTimeEquals after length validation | Ordinary string equality. This primitive does not validate password hashes or conceal length |

#### Password policy and migration

- NIST SP 800-63B-4 requires at least 15 characters for a password used as the only factor. A password used only as part of MFA may use a minimum of 8. Support at least 64 characters, no silent truncation, permit password managers and paste, check a blocklist, avoid arbitrary composition requirements and scheduled changes absent compromise. A club code and a login are identifiers, not extra factors.
- OWASP's Argon2id baseline includes 19 MiB, 2 iterations and parallelism 1. Verify current guidance before deployment. Argon2id requires a reviewed implementation outside the .NET 10 BCL. Account for memory per concurrent verification, queue limits and measured latency on deployment hardware. Do not copy Argon2 settings to PBKDF2. Check any compliance requirements separately.
- Identity's hasher handles its salt and format. Keep hash version and parameters available for verification. After successful verification returning SuccessRehashNeeded, store a new hash using the current policy with a concurrency check. Never overwrite a password changed in the meantime. Password reset and session revocation must be tested separately. Do not log hashes or raw input. A pepper, if adopted, belongs in a separate secret service and needs a recovery and rotation plan.
- Test correct, incorrect, legacy and malformed stored values, concurrent reset, stale session and revocation across replicas. Use generic client messages and bound expensive verification work. Avoid logging personal identifiers as metric dimensions.

#### Key lifecycle

Inventory use, owner, key ID, active version, access policy, rotation trigger, recovery, retirement and compromise procedure. New writes use the active key. Keep older decryption keys only for required data and recovery. Verify restore with historical ciphertext before retirement. For Data Protection, configure shared durable storage for replicas and explicit protection at rest when choosing custom persistence. Key rotation alone does not revoke a user's active session.

For AES-GCM establish nonce uniqueness **per key** across processes, restarts and restores. Enforce usage limits and rotation. The fixture encrypts once with a fresh key and 12-byte nonce and a 16-byte tag. It is not a multi-writer nonce design. Authenticate a canonical context including tenant, purpose, record identity and format version where applicable. Derive expected context from trusted data. Reject failed authentication before using plaintext. A valid older ciphertext may still replay, so check version or freshness separately.

[Identity hasher](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1?view=aspnetcore-10.0) · [NIST](https://pages.nist.gov/800-63-4/sp800-63b.html) · [OWASP password storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html) · [AES-GCM](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm.encrypt?view=net-10.0) · [Data Protection](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0).

### 3. Deserialization and external contracts

Apply the same rules to HTTP, files, queues, cache entries, imports and old persisted data. Internal transport alone does not establish trusted origin.

1. Bound wire bytes, expanded bytes, depth, collection size and processing time separately. Limit before materialization. A maximum depth does not bound a long flat array. A declared Content-Length is insufficient for streaming.
2. Select a fixed DTO and versioned schema. Do not derive a CLR type, assembly name, reflection target or converter from arbitrary input. For System.Text.Json polymorphism use an explicit discriminator allowlist. Reject unknown variants unless a deliberately designed fallback preserves the security decision. Review custom converters independently.
3. For strict commands use AllowDuplicateProperties=false and JsonUnmappedMemberHandling.Disallow when compatible. Decide case sensitivity and aliases. Required presence, explicit null, zero, format and business eligibility are different checks. Reject contradictory representations consistently across gateways and consumers. Never bind tenant, ownership, permissions or server timestamps directly from unrestricted input.
4. For XML configure XmlReaderSettings with DtdProcessing.Prohibit, XmlResolver=null and finite character limits. Pass that reader into downstream processing. Do not reparse with weaker settings. Limit archive expansion separately.
5. Reject BinaryFormatter for untrusted input. The built-in implementation was removed in .NET 9. Do not install compatibility packages to resume unsafe ingestion. For legacy data plan an isolated conversion using bounded readers for a fixed schema and validate data before persistence.
6. Verify errors yield bounded responses without stack traces, source fragments or sensitive values. Assert the handler has not mutated state. For additive response DTOs, strict rejection of new fields can break old clients. Define separate read and write policies.

Local evidence: valid JSON, duplicate, unknown, missing and over-depth requests, XML success, prohibited DTD and character limit. These parser tests do not establish HTTP byte limits or behavior of arbitrary converters. [Microsoft deserialization guidance](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide) · [JSON polymorphism](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism).

### 4. Containers and infrastructure

Review actual running settings and manifests separately. For local work verify the intended Docker context. Do not query another environment or alter its defaults. Avoid exposing a daemon socket to application containers.

| Stage | Decision | Evidence |
|---|---|---|
| Build | Multi-stage build. Use SDK for compilation and a supported runtime image for deployment. Pin digests with an update process. Keep secrets out of build context, ARG, ENV and layers | Compare digest, RID, runtime patch and contents of final stage with approved release. Confirm build secret mounts are short-lived |
| Process | Non-root identity, no privilege escalation, drop capabilities, default or tighter seccomp profile, read-only root | Inspect effective UID, capabilities, NoNewPrivs, mounts and policy. Document each exception and test restart |
| Storage | Mount only necessary paths. Use bounded scratch space. Separate key storage, customer files and diagnostics | Check ownership, retention, restore, permissions and behavior with a full or unwritable volume |
| Network | Expose intended listeners only. Constrain ingress, egress, DNS, backend and metadata access by workload | Verify actual network policy enforcement, trusted proxy chain, TLS termination and which health endpoints return details |
| Workload identity | Dedicated least-privilege service account per workload. Avoid automatic credentials when unused | Review effective permissions, token audience and lifetime. Keep migration and runtime DB roles separate |
| Availability | Resource budgets for CPU, memory, processes, connections and background queues. Graceful termination with bounded drain | Check bounded rejection, readiness, stop behavior and idempotent restart. Do not turn a shared dependency failure into a restart storm |

For Kubernetes evaluate Pod Security Standards Restricted for the deployed cluster version. Account for init and ephemeral containers and platform differences. A manifest is not evidence that the CNI enforces NetworkPolicy. Validate behavior in an authorized isolated environment. Restrict service account token mounting and host access. Document exceptions individually. No cluster is required to begin a modular monolith.

Local evidence: SecurityProbe checks non-root UID, empty effective capabilities, no-new-privileges and a read-only root. The test uses an SDK image for compilation with temporary writable storage. It does not evaluate production images, routing, admission, key storage, seccomp policy or a deployed cluster.

[Docker build](https://docs.docker.com/build/building/best-practices/) · [Build secrets](https://docs.docker.com/build/building/secrets/) · [Pod standards](https://kubernetes.io/docs/concepts/security/pod-security-standards/) · [Network policies](https://kubernetes.io/docs/concepts/services-networking/network-policies/).

### 5. Software supply chain

Define trust from source revision to running artifact. Include SDK, runtime, native dependencies, NuGet direct and transitive packages, build tasks, analyzers, generators, reusable workflows and base images. Generators execute during build even if absent at runtime.

1. **Inventory.** Record revision, target frameworks, RIDs, SDK selection, effective NuGet.Config hierarchy, source owners and resolved versions. Inspect Directory.Packages.props, package source mapping, project.assets.json and private feeds. Do not copy credential-bearing configuration into evidence.
2. **Resolve.** Limit feeds to approved sources. Map internal IDs and transitive packages explicitly. Use an isolated package cache when verifying mapping because already cached packages can bypass lookup. Separate untrusted build jobs from publishing credentials. Do not restore an unknown project on a privileged runner.
3. **Reproduce.** For applications generate and review packages.lock.json. Use dotnet restore --locked-mode on the validated graph. A lock establishes expected content, not safety, provenance or patch freshness. A library lock cannot dictate every consuming application's graph.
4. **Audit.** In an authorized environment with advisory access run dotnet restore -p:NuGetAudit=true -p:NuGetAuditMode=all and dotnet package list --vulnerable --include-transitive --no-restore on SDK 10. Record the date, sources, TFM, package, advisory, severity, applicability and fixed version. Treat audit source failures or absent data as incomplete coverage. Check SDK, container and OS advisories separately. Document exceptions with owner, expiry and compensating control.
5. **Produce.** Build once from the reviewed revision. Retain the artifact digest, dependency inventory or SBOM and provenance attestation. Validate signature, expected issuer, identity of builder, source revision and subject digest under an explicit policy before promoting the same artifact. An SBOM alone does not establish who built it.
6. **Respond.** Locate affected deployments by actual artifact digest, update the smallest supported dependency chain, review lock changes, rebuild, test, re-audit and verify the replacement in deployment. Plan rollback to an acceptable digest. Revoke exposed credentials independently of code rollback.

The offline fixture has no external package references. It checks lock generation and locked restore only, with NuGetAudit explicitly disabled. No conclusion about advisory status, signed provenance, private feeds or CI integrity follows. [NuGet audit](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages) · [Package source mapping](https://learn.microsoft.com/en-us/nuget/consume-packages/package-source-mapping) · [SLSA](https://slsa.dev/spec/v1.2/).

### 6. OWASP Top 10:2025 and ASVS 5.0.0

Use Top 10 to organize risks. Use ASVS for individually verifiable requirements. The following crosswalk is a project-specific selection, not an official one-to-one mapping or an ASVS level assessment. References below are pinned to ASVS 5.0.0. Record IDs as v5.0.0-8.2.2, for example.

| Risk | Selected ASVS IDs without prefix | Evidence to request |
|---|---|---|
| A01 Access control | 8.2.2 | Tenant and resource negative controls for reads, writes, jobs and cache hits |
| A02 Configuration | 15.2.3 | Required production features only, deployment config and effective privileges |
| A03 Supply chain | 15.2.4 | Actual direct and transitive sources, locked graph, approved artifact |
| A04 Cryptography | 11.3.2, 11.3.3, 11.3.4, 11.4.2 | Algorithm policy, integrity, nonce lifecycle and password verification |
| A05 Injection | 1.2.4 | Parameterized values and server-controlled mapping for identifiers |
| A06 Design | 2.3.1 | Valid order of business actions, ownership through transitions and retry semantics |
| A07 Authentication | 6.2.1, 6.2.5, 6.2.9 | Minimum and supported lengths, composition, recovery and rate limits. Apply project policy where stricter |
| A08 Integrity | 1.5.1, 1.5.2, 1.5.3 | Restricted XML, explicit input types and consistent parser behavior |
| A09 Logging and alerts | 16.3.1 | Success and failure events, redaction, delivery and alert ownership |
| A10 Exceptional conditions | 16.5.1–16.5.4 | Safe responses, dependency outage behavior, rollback and last-resort handling |

For each selected requirement record scope, component, tested revision, evidence location, pass/fail/unverified/not applicable, owner and next check. Justify exclusions. A partial lab check must never close an entire ASVS requirement. For a formal assessment import the exact release, select the target assurance level, evaluate every applicable requirement and retain the evidence independently.

[OWASP Top 10](https://owasp.org/Top10/2025/) · [ASVS stable release and identifiers](https://owasp.org/www-project-application-security-verification-standard/).

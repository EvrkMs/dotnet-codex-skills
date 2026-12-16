---
name: dotnet-security
description: Review and implement defensive C# and ASP.NET Core security. Use for native buffer ownership and lifetime across P/Invoke, callbacks and cancellation, release responsibility, unsafe memory safety, tenant isolation, RBAC, authentication, cookies, secrets, data protection, password hashing, cryptography, untrusted deserialization, container hardening, NuGet supply chain, CI/CD release gates, build isolation, provenance, artifact promotion and OWASP ASVS verification. Leave IL and JIT explanations to csharp-runtime-internals.
---

# Defensive .NET review

For nontrivial reviews and experiments load [decision table and verification protocol](references/research.md). For a narrow question use only the relevant section. Lab results describe synthetic fixtures. For reproduction in the source repository see docs/lab/run.sh and docs/skill-audit.md. Never assume those files exist in another project.

Scope to the requested trust boundary. Read project target, registration, pipeline and affected data flow. Use repository code and isolated test fixtures. Never print live credentials, tickets or customer records.

1. Trace the caller and tenant from validated identity to query, cache, job and audit. Compare route metadata, effective policies, fallback and direct module entry points. Require an explicit decision for anonymous endpoints. Check resource ownership and current permission at mutation time.
2. Distinguish scheme, ticket validation and authorization. Check issuer-specific validation, expiry, revocation guarantees and key persistence across replicas. For cookie writes verify antiforgery separately from CORS. Confirm trusted proxy settings against actual topology.
3. Review input DTO allowlists, size limits, parameterized values and allowlisted identifiers. Check error bodies, secret configuration, structured logs and shared caches for unintended disclosure. Review direct and transitive dependencies against current vendor advisories for the exact versions.
4. Verify with synthetic tenants sharing local IDs. Include denial without side effects, stale rights after revocation, expired session, warmed cache and direct service calls where applicable. Distinguish missing permission from unavailable authorization data.

## Focused review

Select relevant sections of [the research guide](references/research.md) by boundary. For explanations give the invariant and a small example. For changes preserve compatibility or document migration and rollback. For reviews record evidence and untested assumptions.

1. Memory and interop. Trace length units, ownership, pinning and release through cancellation and native callbacks. Match the ABI per target. Prefer managed APIs. Verify cleanup on failure.
2. Credentials and crypto. Separate password verification, reversible protection and signing. Check migration, key access, rotation, nonce uniqueness and rejection of altered data before use.
3. Deserialization. Identify permitted DTOs, type selection, duplicate handling, byte and depth limits. Verify malformed input cannot trigger side effects.
4. Infrastructure. Compare declared and effective privileges, writable paths, network access, secret mounts and resource limits. Record missing deployment evidence as unverified.
5. Supply chain. Trace source mapping, locked restore, transitive advisories, build identity and artifact provenance. Distinguish an unavailable advisory feed from a clean audit.
6. OWASP. Use Top 10 for prioritization. Map selected ASVS requirements by version and ID to concrete evidence. Never claim full coverage from a sample.

For isolated reproduction with Linux Docker run bash on [run.sh](references/lab/run.sh) from its directory. Inspect [SecurityProbe](references/lab/probe/Program.cs) for the exact cases. Offline restore disables NuGet audit only for this fixture. Never transfer that setting to application builds.

Report evidence by file and line, affected boundary, assumptions, impact, minimal mitigation and verification. Do not infer a production vulnerability solely from missing deployment configuration. For formal threat models use security-threat-model when requested.

Sources: [resource authorization](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased), [antiforgery](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery).

For CI/CD trust, promotion or rollback review follow the [delivery guide](references/delivery/guide.md). Distinguish a digest comparison from verified provenance. See the [disposable release lab](references/delivery/lab/run.sh) for negative controls. Do not deploy or publish from a review.

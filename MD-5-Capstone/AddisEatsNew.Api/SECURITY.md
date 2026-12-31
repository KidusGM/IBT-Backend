# Security Review — AddisEats API

## Scope checked
Authentication, token validation, endpoint authorization, order ownership, CORS, transport headers, rate limiting and upload validation were reviewed in the implementation.

## Threat model
1. Spoofing — password hashing and signed JWT bearer tokens.
2. Tampering — server-derived authenticated user identity; file extension/MIME/signature validation.
3. Repudiation — correlation IDs and structured logging.
4. Information disclosure — generic authentication errors and private no-store delivery-confirmation responses.
5. Denial of service — rate limits and upload/request size limits.
6. Elevation of privilege — fallback authenticated-user policy, role policy and order-owner resource handler.

## Operational requirements
- Configure `JWT_SIGNING_KEY` using a secret store or environment variable; never commit it.
- Configure exact CORS origins in `AllowedOrigins`.
- Store uploads and email outbox outside source control; `App_Data/` is ignored.
- Rotate any signing key that has ever been committed.
- Run tests for unauthorized access (401), cross-account access (403), malicious uploads and rate-limit responses (429) before deployment.

## Known gaps requiring production hardening
The starter project has no database/EF Core context. User, refresh-token and order state currently uses in-memory stores; refresh revocation is not durable across restarts. The development email channel writes `.eml` files and the dead-letter record is file-backed, not a database table. Notification preferences, SMTP/provider integration, durable outbox processing, restaurant resource ownership persistence, and automated integration tests must be added when the production persistence/provider choices are established. Do not treat this starter implementation as production-ready.


## Realtime hub security
- Hub payloads are restricted to a status-change DTO; access tokens, full order entities and customer personal data are never broadcast.
- Every order-group join is authorized against the order resource using the same `OrderOwner` handler as HTTP access; unauthorized joins are refused with `HubException`.

## AI complaint classification security
- Complaint text is redacted before provider transmission; prompts and raw complaint content are never logged, and provider output is allow-listed/validated before storage.

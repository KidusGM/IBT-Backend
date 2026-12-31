# AddisEats Day 12 Exercises - API Security

Eight exercises against the supplied AddisEats capstone. Exercise 1 records the threat model in `SECURITY.md` before the implementation changes. One commit per exercise.

1. Answer the six threat-model questions in `SECURITY.md` against the actual endpoints, including controls that were already in place.
2. Attempt registration with `"role": "Restaurant"`. Public registration now uses a DTO with no role field and always creates a Customer. Unknown JSON fields are rejected. See the before/after test record.
3. Attempt order creation with `totalEtb` and `customerId`. The request DTO accepts only `restaurantId`; unknown fields are rejected. Customer identity comes from the JWT. See the test record and pricing limitation.
4. CORS origins are read from `Cors:AllowedOrigins` in configuration. The Module 3 Vite origin is retained as the default; verify your frontend origin locally.
5. Security headers middleware adds four headers and removes `Server`. Capture the response headers in the browser network tab and save `security-headers.png` here.
6. Request bodies are capped at 2 MiB, pagination page size is clamped to 100, and there are currently no collection-valued DTO properties requiring `[MaxLength]`. Test a body over 10 MB and record the response.
7. The JWT key is removed from `appsettings.json`. Set it with `dotnet user-secrets set "Jwt:Key" "<your-unique-secret-at-least-32-bytes>"` and confirm Development startup.
8. Auth routes have a 5/minute limit and order routes have a 10/minute limit. Rejections include `Retry-After`; exceed each limit and record the result.

See `SECURITY.md` and `SECURITY-TEST-RECORD.md` for the threat model, implementation details and evidence checklist. Runtime results and the requested screenshot must be captured on your machine; they are not fabricated in this archive.

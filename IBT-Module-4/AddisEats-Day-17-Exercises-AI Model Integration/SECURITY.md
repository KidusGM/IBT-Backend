# AddisEats API Security Review

This is the pre-change threat-model record for the endpoints present in this capstone. It records existing protections as well as gaps; it is not a penetration-test certification.

## Six threat-model questions

### 1. What are we protecting?

- User credentials, password hashes, access tokens, refresh-token values and their hashes.
- Customer identity and order ownership (`CustomerId`).
- Restaurant identity, restaurant ownership and menu data.
- Order totals and other business data.
- API availability and the integrity of registration, authentication, order and menu operations.

### 2. Who/what are the trust boundaries?

- Every HTTP request from a browser, mobile client, script or other network client is untrusted.
- JSON request bodies, query-string pagination values, headers, cookies/tokens and origin headers are untrusted input.
- The API process, configured signing key, in-memory services and server-side authorization checks are trusted components.
- The browser frontend is a separate origin and is not trusted to enforce API authorization or pricing.

### 3. Who might attack it, and what can they do?

An unauthenticated internet user can call public registration/login/browse endpoints, submit malformed or oversized requests, and attempt credential guessing or resource exhaustion. An authenticated customer, restaurant or courier can attempt horizontal privilege escalation by changing IDs or submitting properties that should be server-controlled. A compromised frontend cannot be treated as a trusted source of identity, role or price.

### 4. What are the entry points?

- `POST /api/v1/auth/register`, `/login`, `/refresh`, `/logout`
- `GET /api/v1/restaurants` and `GET /api/v1/restaurants/{restaurantId}/menu`
- `POST /api/v1/restaurants/{restaurantId}/menu`
- `GET /api/v1/orders`, `GET /api/v1/orders/{id}`, `POST /api/v1/orders`
- JSON bodies, route IDs, query parameters (`area`, `page`, `limit`), CORS origin and authorization headers.

### 5. What can go wrong?

- A caller self-registers as `Restaurant` or `Courier` and gains privileged role claims.
- A customer forges `customerId` or `totalEtb` to create an order for another user or manipulate its price.
- A customer reads another customer's order, or a restaurant reads an unrelated restaurant's order.
- A hostile origin reads browser-accessible API responses.
- Missing security headers increase exposure to content sniffing, framing and unsafe resource loading.
- Large request bodies, huge page sizes, repeated login attempts or order requests exhaust resources.
- A committed JWT signing key allows an attacker with repository access to mint valid tokens.

### 6. What controls exist or were added?

- Registration now accepts only mobile number and password and assigns `Customer` on the server. Privileged roles are not selectable through public self-registration.
- Unknown JSON properties are rejected. Order creation accepts only `restaurantId`; client `totalEtb` and `customerId` are not accepted. The current capstone has no order-line/quantity DTO, so the server records `0 ETB` until server-side line-item pricing is implemented; do not treat this placeholder as a production checkout implementation.
- JWT authentication, fallback authentication policy, role/claim policy, customer-order ownership and restaurant-order authorization remain enabled.
- CORS allows only configured named origins (`Cors:AllowedOrigins`). This is a browser control, not authentication.
- Four response headers are added and the `Server` header is removed.
- Request bodies are limited to 2 MiB; restaurant page size is clamped to 100.
- Auth routes are limited to 5 requests per minute per IP; order routes are limited to 10 requests per minute per authenticated user (IP fallback). Rejections return 429 and `Retry-After`.
- The JWT signing key is supplied through .NET user-secrets in Development and is absent from `appsettings.json`.

## Endpoint-specific authorization notes

| Endpoint | Main security concern | Control in this project |
|---|---|---|
| `POST /api/v1/auth/register` | Privilege escalation | Customer-only server-assigned role; strict request DTO; auth rate limit |
| `POST /api/v1/auth/login` | Credential guessing | Auth rate limit; password hash verification |
| `POST /api/v1/auth/refresh` | Token replay | Refresh-token hash, rotation/revocation; auth rate limit |
| `POST /api/v1/auth/logout` | Unauthorized token revocation | Refresh-token validation; auth rate limit |
| `GET /api/v1/restaurants` | Unbounded enumeration | Page size clamped to 100 |
| `GET /api/v1/restaurants/{id}/menu` | Public data exposure | Deliberately public menu read; route ID lookup |
| `POST /api/v1/restaurants/{id}/menu` | Unauthorized menu modification | Restaurant role, verified claim and restaurant ownership check |
| `GET /api/v1/orders` | Cross-user/restaurant data access | Authenticated user; scoped results by role/identity |
| `GET /api/v1/orders/{id}` | Insecure direct object reference | Resource authorization handlers for customer owner or restaurant |
| `POST /api/v1/orders` | Forged identity/price and request flooding | Customer-only; server-derived customer ID; no client total/customer ID; order rate limit |

## Verification record

The source archive does not contain runtime request/response captures, browser network screenshots, or evidence of the Module 3 frontend being run against this version. Those results must be recorded after running the project locally; they are intentionally not represented as completed tests here. Use `SECURITY-TEST-RECORD.md` for the before/after observations and screenshot checklist.

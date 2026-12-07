# API Security Exercise Test Record

Record the actual result from your local run. Do not mark a test as passed until you have observed the response.

## Exercise 1 - Threat model

Completed in `SECURITY.md` before the implementation changes. The review records assets, trust boundaries, attackers, entry points, threats and controls, including controls that already existed.

## Exercise 2 - Registration role injection

Request to test (before change):

```http
POST /api/v1/auth/register
Content-Type: application/json

{"mobileNumber":"0911000199","password":"Customer@999","role":"Restaurant"}
```

Original code accepted `Role` from `RegisterRequest` and would create the account with that role if the value was one of the supported roles. This was a privilege-escalation vulnerability in the supplied source.

After change, `RegisterRequest` contains only `MobileNumber` and `Password`, registration always assigns `Customer`, and unmapped JSON properties are rejected. Expected response for the same body: `400 Bad Request` due to the extra `role` property. Also test without `role`: expected `201 Created` with `Role: Customer`.

Observed before: not executed from the supplied archive.

Observed after: ______________________________

## Exercise 3 - Forged order properties

Request to test:

```http
POST /api/v1/orders
Authorization: Bearer <customer-token>
Content-Type: application/json

{"restaurantId":1,"totalEtb":1,"customerId":2}
```

Supplied source accepted `TotalEtb` from the request DTO but did not accept `CustomerId` (customer ID came from the token). After change, the DTO contains only `RestaurantId` and unmapped JSON properties are rejected. Expected response for the body above: `400 Bad Request`. Test each extra property separately as well to establish its individual result.

Observed before: not executed from the supplied archive.

Observed after (`totalEtb`): ______________________________

Observed after (`customerId`): ______________________________

Important implementation note: this capstone has no order line-item/quantity DTO or price calculation model. The updated endpoint does not trust a client total and currently records `0 ETB`; implement server-side line-item pricing before using this as a real checkout flow.

## Exercise 4 - CORS

Allowed origins are read from `Cors:AllowedOrigins` in `appsettings.json`. The default retains the Module 3 Vite origin `http://localhost:5173`. Confirm the actual frontend origin matches the configured value and test from the browser.

Observed frontend result: ______________________________

## Exercise 5 - Security headers

Middleware adds these four headers:

- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `Referrer-Policy: strict-origin-when-cross-origin`
- `Content-Security-Policy: default-src 'self'; frame-ancestors 'none'; object-src 'none'`

It removes `Server`; Kestrel server-header emission is also disabled.

Screenshot checklist: run the API, open DevTools → Network, select an API response, open Response Headers, and capture all four headers plus the absence of `Server`. Save the screenshot in this folder as `security-headers.png`.

Screenshot captured: Yes / No

## Exercise 6 - Request and collection limits

- Request body limit: 2 MiB (Kestrel, IIS and request-body middleware).
- Current DTOs contain no collection-valued properties, so there is no DTO collection requiring `[MaxLength]` in this source version. Revisit this requirement whenever a collection property is introduced.
- Restaurant page size is clamped to 1–100; `page` must be positive.

Send a body larger than 10 MB to an endpoint that reads a body. Expected response: `413 Payload Too Large`.

Observed 10 MB response: ______________________________

## Exercise 7 - JWT signing key in user secrets

`Jwt:Key` has been removed from `appsettings.json`. In Visual Studio Package Manager Console or a terminal in this project directory, run:

```powershell
dotnet user-secrets set "Jwt:Key" "Replace-With-A-Unique-Random-Key-At-Least-32-Bytes"
```

Use a unique secret locally; do not commit it or paste it into this document. Start the application in Development and confirm it starts and issues/validates tokens. The project has a `UserSecretsId` so the ASP.NET Core configuration provider loads the secret automatically in Development.

Application started with local secret: Yes / No

Confirmed `appsettings.json` has no `Jwt:Key`: Yes / No

## Exercise 8 - Rate limits

- Auth endpoints: 5 requests per minute per client IP.
- Order endpoints: 10 requests per minute per authenticated user (IP fallback).
- Rejected requests return `429 Too Many Requests` and a `Retry-After` header in seconds.

Send more than the configured number of requests within one minute to an auth endpoint, then repeat against an order endpoint using a valid token.

Auth limit response and `Retry-After`: ______________________________

Order limit response and `Retry-After`: ______________________________

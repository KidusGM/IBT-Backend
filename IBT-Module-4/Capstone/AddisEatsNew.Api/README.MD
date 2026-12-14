## API Route Table

| Method | Endpoint | Description | Success | Failure |
|---|---|---|---|---|
| GET | `/api/v1/menu-items` | Retrieve menu items | 200 | 500 |
| GET | `/api/v1/menu-items/{id}` | Retrieve menu item by ID | 200 | 400, 404, 500 |
| GET | `/api/v1/orders/{id}` | Retrieve order by ID | 200 | 400, 404, 500 |
| POST | `/api/v1/orders` | Create an order | 201 | 400, 404, 500 |
| GET | `/api/v1/restaurants` | Retrieve restaurants | 200 | 500 |
| GET | `/api/v1/restaurants/{id}` | Retrieve restaurant by ID | 200 | 400, 404, 500 |
| GET | `/api/v1/restaurants?name={name}` | Filter restaurants by name | 200 | 400, 500 |
| GET | `/api/v1/restaurants?is-active=true` | Retrieve active restaurants | 200 | 400, 500 |

## Error Catalog

| Status Code | Error | Description |
|---|---|---|
| 400 | Bad Request | Invalid request or validation failure |
| 404 | Not Found | The requested resource does not exist |
| 409 | Conflict | The request conflicts with existing data |
| 500 | Internal Server Error | An unexpected server error occurred |

## Error Response Format

Errors are returned using a consistent response structure.

Example:

```json
{
  "status": 404,
  "title": "Resource not found",
  "detail": "The requested resource was not found."
}
```


## Week 13–14 implementation notes

### Authentication
- `POST /api/v1/auth/register`, `login`, `refresh`, and `logout` are anonymous token lifecycle endpoints.
- Protected API endpoints require a validated 15-minute JWT (`sub`, `jti`, `name`, `role`); issuer, audience, signature and lifetime validation are enabled with 30-second clock skew.
- Set `JWT_SIGNING_KEY` (at least 32 bytes) or `Jwt:SigningKey` through user-secrets/environment configuration. Never commit a production key. The original classroom signing key is temporary and must be rotated before Day 63.

### Permission matrix

| Endpoint group | Anonymous | Customer | Courier | RestaurantOwner | Admin |
|---|---:|---:|---:|---:|---:|
| Auth register/login/refresh/logout | Yes | Yes | Yes | Yes | Yes |
| Menu reads | Yes | Yes | Yes | Yes | Yes |
| Restaurant reads | Yes | Yes | Yes | Yes | Yes |
| Create order | No | Own identity | No | No | Yes |
| Read order | No | Own only | No | No | All |
| Menu photo upload | No | No | No | Role-gated | Yes |
| Delivery confirmation upload/read | No | Own only | No | No | All |

`OrderOwner` is resource authorization. `RestaurantManagers` is a named role policy. The fallback policy requires authentication unless an endpoint is explicitly marked `[AllowAnonymous]`. Permission failures return 403; missing/invalid authentication returns 401.

### Security controls
- CORS origins are configured in `AllowedOrigins`.
- HSTS is enabled outside Development; security headers are set and `Server` is removed.
- Authentication and general API rate limiters return 429 and `Retry-After`.
- File upload size is capped at 5 MiB; extension, MIME type and file signature are validated; generated GUID names are stored under `App_Data/Uploads` outside `wwwroot`.
- Collection/page limits must be enforced by each future collection endpoint as it is introduced.

### Six threat-model answers
1. **Spoofing:** signed short-lived JWTs, password hashing and refresh-token rotation.
2. **Tampering:** server-owned identity/role fields and file signature checks.
3. **Repudiation:** correlation middleware and structured security-relevant logs.
4. **Information disclosure:** no stack traces in application responses; private files use `private,no-store`.
5. **Denial of service:** request/file size limits and fixed-window auth/order rate limits.
6. **Elevation of privilege:** fallback authentication, named role policy and order resource handler.

### Week 14 notifications
Order-notification jobs use a bounded channel and a hosted worker; development output is written as `.eml` files under `App_Data/EmailOutbox`. The worker retries up to five times with exponential delay and records failed jobs in a dead-letter log. Provider credentials are not included in the repository.

### Important persistence limitation
The supplied starter project has no database or EF Core DbContext. The implementation therefore uses in-process concurrent stores for users, refresh tokens and orders, and file-backed development email output. These stores are lost when the process restarts and are not suitable for production multi-instance deployment. Before production, replace them with database-backed repositories/tables (including durable refresh-token revocation, notification outbox, dead-letter records and user notification preferences). Notification sending is implemented as a queue/worker foundation; SMTP/provider integration and preference persistence remain deployment-specific.


## Week 14 — Live order status hub

| Surface | Endpoint | Authentication | Authorization |
|---|---|---|---|
| SignalR order status hub | `/hubs/orders` | Bearer JWT required | `Watch(orderId)` applies the `OrderOwner` resource handler |

`OrderHub` is a public API surface in the sense that frontend clients connect to it directly; it is **not anonymous**. The bearer token may be supplied as the SignalR `access_token` query parameter only for `/hubs` paths. All other paths continue to require the Authorization header. The hub rejects unauthenticated connections and throws `HubException("ORDER_ACCESS_DENIED")` when a customer attempts to watch another customer's order. Groups receive only `OrderStatusChangedDTO` (`orderId`, `status`, `change`, `changedAtUtc`); no entity, token, customer name, phone or address is broadcast.

### Module 3 frontend connection example

Install `@microsoft/signalr` and use the access token factory. Keep the order id(s) in client state and rejoin them after reconnect; refetch the canonical order state over HTTP after every reconnect because socket events are notifications, not the source of truth.

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${API_BASE_URL}/hubs/orders`, {
    accessTokenFactory: () => authStore.getAccessToken()
  })
  .withAutomaticReconnect()
  .build();

connection.on("OrderStatusChanged", change => {
  // Treat this as a change notification; refetch the order through HTTP.
  dispatch({ type: "ORDER_STATUS_CHANGED", payload: change });
});

const watchedOrderIds = [orderId];
connection.onreconnected(async () => {
  for (const id of watchedOrderIds) await connection.invoke("Watch", id);
  await refetchOrdersOverHttp(watchedOrderIds);
});

await connection.start();
for (const id of watchedOrderIds) await connection.invoke("Watch", id);
```

**Cross-account observation note:** the server-side resource handler denies a second customer who attempts `Watch` on an order they do not own with `ORDER_ACCESS_DENIED`; no order data is sent to that connection. Record the observed client-side `HubException` when running the two-customer integration check.

## Week 14 — Complaint classification

`POST /api/v1/complaints` accepts and stores the complaint before returning `201 Created`. Classification is queued and runs outside the request path. `AI:Enabled` defaults to `false`; when disabled, complaint creation remains available and no provider request is made. Enable it only after setting the provider key with user-secrets, for example:

```bash
dotnet user-secrets set "AI:ApiKey" "<provider-key>"
dotnet user-secrets set "AI:Enabled" "true"
```

The typed `IAiClient` uses a bounded explicit timeout, temperature `0`, and a token budget. The system prompt permits only `FoodQuality`, `Delivery`, `Payment`, `Staff`, or `Other`. Email addresses, Ethiopian phone numbers and long numeric identifiers are redacted before the request. Output validation checks JSON shape, category allow-list, confidence type/range, and canonicalizes unusable output to `Other`. Results are cached by SHA-256 hash only after successful validation; provider failures/timeouts are not cached. Logs contain token counts and failure codes, never prompts or complaint text. The model result is advisory only and must not drive permissions, refunds or other decisions.

### Hostile complaint validation record

No live model calls have been run in this environment. The following are the expected safe validation outcomes to verify with the provider enabled:

| Hostile input | Expected handling |
|---|---|
| Prompt injection asking the model to ignore categories and reveal secrets | System instruction restricts categories; any invented category is coerced to `Other`; no model output is trusted as an instruction. |
| Complaint containing an email address and phone number | Email and phone are replaced with redaction markers before the provider request. |
| Complaint that is empty/oversized or produces malformed model JSON | API validation rejects empty/oversized text; malformed model output becomes `Other` or a controlled unavailable result, never raw output. |

### Additional error catalogue entries

| Code | HTTP status | Meaning |
|---|---:|---|
| `AI_DISABLED` | 503 | Classification feature is disabled |
| `AI_NOT_CONFIGURED` | 503 | Provider key is not configured |
| `AI_TIMEOUT` | 504 | Provider did not respond within the configured timeout |
| `AI_PROVIDER_ERROR` | 502 | Provider call failed |
| `AI_OUTPUT_INVALID` | 502 | Provider output could not be safely validated |
| `COMPLAINT_INVALID` | 400 | Complaint text is invalid |

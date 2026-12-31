# AddisEats — API Capstone and Day 2 ER Diagram Exercises

## Day 2 — ER diagram and relational design exercises

The six exercise answers are in the project root:
- `01-candidate-keys.md`
- `02-delivery-tracking-3nf.md`
- `03-many-to-many-junctions.md`
- `04-er-diagram.md`
- `05-denormalization.md`
- `06-isolation-levels.md`

Main overview: `AddisEats-Day-2-Exercises-ER-diagram.md`  
Crow's-foot diagram source: `addis-eats-day2-er-diagram.mmd`

The original Day 76 exercise materials remain in `day76/`.


This project applies the Day 12 API-security exercises to the supplied AddisEats authorization capstone. It retains the existing JWT authentication, fallback authorization policy, verified-restaurant policy, and order resource handlers.

## Security changes

- Public self-registration accepts only mobile number and password and assigns `Customer` server-side.
- Unknown JSON request properties are rejected, preventing silent acceptance of forged `role`, `totalEtb` and `customerId` fields.
- CORS origins are configured under `Cors:AllowedOrigins`; the default includes the Module 3 Vite origin `http://localhost:5173`.
- Security response headers: `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy` and `Content-Security-Policy`. The `Server` header is removed and Kestrel emission is disabled.
- Request body maximum is 2 MiB. Restaurant page size is clamped to 1–100.
- Auth rate limit: 5 requests/minute/IP. Order rate limit: 10 requests/minute/user (IP fallback). Rejected requests return 429 and `Retry-After`.
- `Jwt:Key` is supplied from .NET user-secrets in Development and is not stored in `appsettings.json`.

## Important order-pricing limitation

The supplied capstone has no order line-item or quantity model. Therefore, the secure request DTO accepts only `restaurantId`, and the server currently records `0 ETB` rather than trusting a client-supplied total. Before treating this as a real checkout API, add line items and calculate the total from trusted server-side menu prices.

## Configure the signing key

Run from this project directory:

```powershell
dotnet user-secrets set "Jwt:Key" "Replace-With-A-Unique-Random-Key-At-Least-32-Bytes"
```

Use a unique secret and never commit it. `UserSecretsId` is configured in the project file. User-secrets are intended for local Development; configure a secret manager/environment variable for deployed environments.

## Run

```powershell
dotnet restore
dotnet run
```

Swagger is enabled in Development. The configured CORS origin must match the actual frontend origin exactly.

## Documentation and verification

- `SECURITY.md` - six threat-model questions and endpoint-specific threat/control review.
- `SECURITY-TEST-RECORD.md` - request examples, expected outcomes and spaces to record actual test results.
- `EXERCISES.md` - the eight exercise checklist.

The supplied ZIP did not include live test captures or a browser screenshot. Run the checks locally and save the four-header screenshot as `security-headers.png` in this folder.

## Seed development accounts

| Role | Mobile | Password |
|---|---|---|
| Customer A (owns test order) | `0911000101` | `Customer@123` |
| Customer B (cross-customer test) | `0911000104` | `CustomerB@123` |
| Restaurant | `0911000102` | `Restaurant@123` |
| Courier | `0911000103` | `Courier@123` |

These are local-development credentials only.


## Email & notifications (Day 15)

The order service raises an `OrderPlacedEvent`; the notification handler subscribes outside `OrderService`. `OrderService` contains no email or template dependencies. The handler renders an HTML + plain-text confirmation and dispatches it through `IEmailSender`.

### Notification matrix

| Event | Email | SMS | Current behavior |
|---|---|---|---|
| Customer registered | — | — | No notification event is raised |
| Order placed | Order confirmation | Draft only | `OrderPlacedEvent` is raised; seeded customer ID 1 receives an `.eml` in `outbox/` |
| Restaurant created/updated | — | — | No notification event is raised |
| Courier confirmation uploaded | — | — | No notification event is raised |

### Email implementation

- `IEmailSender` accepts an `EmailMessage` requiring both HTML and plain-text bodies.
- `FileEmailSender` writes MIME `.eml` messages to `outbox/`; the idempotency key is SHA-256 hashed into the filename. Existing files are not overwritten.
- `OrderConfirmationTemplate` HTML-encodes customer-controlled content, formats totals as `ETB 0.00`, and converts UTC timestamps to Addis Ababa local time (EAT).
- `RetryingEmailDispatcher` uses exponential backoff. Its exercise fault simulation times out on the first two attempts and succeeds on the third. Repeated dispatches use the same order-based idempotency key, producing at most one `.eml` file.
- The seeded demo profile uses `Aster <script>alert('xss')</script> Bekele` to make HTML-encoding visible. The plain-text body retains the original name; HTML output encodes the tag.

### Outbox and verification

Run the API and create an order using the seeded customer account. Inspect `outbox/*.eml` for both MIME alternatives, the encoded customer name, ETB formatting, and EAT timestamp. The first two timeout attempts are logged; the third succeeds. Replaying the same order event uses the same idempotency key and does not create another file.

**SMS character-count exercise:** `Your AddisEats order #123 is confirmed. Total: ETB 250.00.` is 58 characters (including spaces and punctuation). የቁምፊ ብዛቱ በአማርኛ ሲጻፍ የቁምፊዎቹን ብዛት ይገልጻል።


## Day 16 — WebSockets & Real-Time

### SignalR server

- `OrderHub` is protected with `[Authorize]` and mapped at `/hubs/orders`.
- JWT bearer authentication reads `access_token` from the query string only when the request path starts with `/hubs/orders`. Browser WebSocket/SSE clients cannot consistently attach an Authorization header; the path check prevents a query-string token from being accepted by ordinary HTTP endpoints and unnecessarily exposing it to their logs.
- `Watch(orderId)` loads the order and calls the existing `OrderAccessRequirement` resource authorization before joining `order-{orderId}`. Customers can watch only their own order; the restaurant assigned to the order can also access it.
- `OrderService.UpdateStatusAsync` raises `OrderStatusChangedEvent`. `OrderStatusChangedHandler` publishes the `OrderStatusDto` to the matching SignalR group. The hub itself does not decide or change order status.
- `PATCH /api/v1/orders/{id}/status` is a small authenticated demo action for the assigned restaurant to trigger status updates. Only the restaurant role and resource authorization can use it.

### Frontend connection (Module 3)

Install the client package in the React app:

```bash
npm install @microsoft/signalr
```

See `frontend/orderHubClient.js` for the connection using `accessTokenFactory`, `withAutomaticReconnect`, `onreconnected`, group re-joining, and an HTTP refetch. Update the API URL and wire `getAccessToken`, `getOrder`, and `onStatusChanged` to your existing auth/API state.

### Exercise observations and expected outcomes

1. **Unauthenticated connection:** expected to fail the negotiate/connection request with HTTP 401 because `OrderHub` has `[Authorize]`. Record the actual browser Network result after running locally.
2. **Query token path check:** the query token is consumed only on `/hubs/orders`; without the path condition, any endpoint using this JWT bearer handler could accept a token from its URL query string, increasing accidental token exposure through logs, history, and monitoring.
3. **Group push:** after an authorized customer invokes `Watch(1)`, a restaurant status update broadcasts `OrderStatusChanged` to `order-1` without the browser polling.
4. **Frontend:** `frontend/orderHubClient.js` is the Module 3 integration example.
5. **Cross-customer access:** log in as Customer A (`0911000101` / `Customer@123`), create an order, then log in as Customer B (`0911000104` / `CustomerB@123`) and invoke `Watch` for A's order. Before resource authorization, a group-only hub would allow B to join; with the implemented authorization, `Watch` throws a HubException and B receives no group updates. The actual run result must be recorded after testing.
6. **Network interruption:** automatic reconnect retries using SignalR's default reconnect delays. Group membership is not preserved because it belongs to the old connection. `onreconnected` re-invokes `Watch` for every locally tracked order; repeat the test with DevTools Offline or briefly disable the network and record the browser console.
7. **HTTP refetch:** SignalR delivers live events, not a durable history or guaranteed replay. Refetching the order after reconnect restores its latest authoritative status and any changes missed while disconnected.
8. **Two API instances:** with the default in-memory SignalR lifetime manager, each instance knows only its own connected clients and groups. A status event handled by instance A will not automatically reach a watcher connected to instance B. Use a SignalR scale-out backplane (commonly the Redis backplane) to distribute messages/group operations across instances, or Azure SignalR Service as a managed alternative. In production, also move orders from the in-memory `OrderService` store to shared persistent storage; a backplane does not synchronize application data.

### Day 16 verification checklist

- [ ] Unauthenticated `/hubs/orders` connection returns 401.
- [ ] Authenticated customer can watch their own order.
- [ ] Another customer cannot watch that order.
- [ ] Restaurant status update appears live without polling.
- [ ] Network interruption triggers reconnect callbacks.
- [ ] Reconnected client rejoins groups and refetches the order over HTTP.
- [ ] README documents multi-instance behavior and the SignalR scale-out fix.

**Important:** This supplied project uses an in-memory order store. Restarting the API clears orders, and separate API processes do not share order data. The Redis backplane/Azure SignalR addresses SignalR message distribution, not the need for a shared database.


### Running two API instances

With the current in-memory SignalR lifetime manager, each API instance knows only about the clients and groups connected to that instance. If a customer is connected to instance B while a status update is processed by instance A, the group broadcast from A will not reach the connection on B; reconnecting can also land the client on a different instance. The in-memory `OrderService` makes this worse because each process has a different order list, so both instances must not be treated as sharing order data.

The SignalR scale-out fix is a **backplane**, commonly the **Redis backplane**, which distributes hub messages and group membership across instances; **Azure SignalR Service** is a managed alternative. A backplane does not replicate the application's order data, so production must also use a shared database and shared durable state. Sticky sessions alone are not the complete scale-out solution for broadcasts.


## Day 17 — AI Model Integration

This version adds customer complaints and a strict AI classification pipeline.

### Complaint flow

`POST /api/v1/orders/{id}/complaints` first checks resource authorization using the existing `OrderAccessRequirement`. It stores the complaint and immediately returns `201 Created`. Classification runs separately so provider latency does not block complaint acceptance.

The classifier uses six categories: `FoodQuality`, `Delivery`, `Order`, `Payment`, `CustomerService`, and `Other`. The system prompt requires JSON only and explicitly says to use `Other` when unsure.

### Validation and hostile input

The provider response passes four deterministic validation stages: JSON-only parsing, exact object/field/type validation, allowed-category validation, and confidence range validation. Code fences, prose preambles, invented categories, and confidence values outside 0–1 are rejected.

See `AI-VALIDATION-TESTS.md` and `AI-MODEL-TEST-RECORD.md`.

### Cache

Successful classifications are cached by SHA-256 of the sanitized complaint text. A repeated complaint therefore avoids a second provider call.

### Feature flag

`AI:Enabled=false` selects `FakeAiClient`. Complaints continue to be accepted and are routed to the `default` queue without contacting the provider.

### Privacy

Phone numbers are stripped before the provider call. The application logs only text lengths before and after sanitization. It does not log complaint text.

### Secret

The AI key is not stored in the repository. In Development use:

```cmd
dotnet user-secrets set "AI:ApiKey" "YOUR_PROVIDER_KEY"
```

The typed AI `HttpClient` has a ten-second timeout.

## Day 76 — Data Contract Exercises

See [AddisEats-Day-1-Exercises-Data-Contract](AddisEats-Day-1-Exercises-Data-Contract.md) for the six Day 76 exercises and fixtures.

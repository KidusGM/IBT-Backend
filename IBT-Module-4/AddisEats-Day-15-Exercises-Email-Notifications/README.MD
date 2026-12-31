# AddisEats Day 12 - API Security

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
| Customer | `0911000101` | `Customer@123` |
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

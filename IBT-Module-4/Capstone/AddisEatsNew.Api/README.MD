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

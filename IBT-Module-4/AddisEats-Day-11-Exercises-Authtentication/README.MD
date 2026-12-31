# AddisEats Day 11 - Authentication

This capstone now implements the eight Day 11 authentication exercises.

## Implemented

1. User entity with Ethiopian mobile number, password hash, and role, plus Customer, Restaurant, and Courier seed users.
2. `POST /api/v1/auth/register` using `PasswordHasher<User>`, with a response DTO that never exposes the password or password hash.
3. `POST /api/v1/auth/login` with a 15-minute JWT access token and 14-day opaque refresh token.
4. JWT bearer validation with issuer, audience, lifetime, and signing-key validation enabled and a 30-second clock skew. Authentication runs before authorization.
5. Protected order endpoints with `[Authorize]` and documented 401 responses.
6. `POST /api/v1/auth/refresh` with refresh-token rotation, revocation, `ReplacedBy`, and old-token reuse rejection.
7. `POST /api/v1/auth/logout` that revokes the refresh token while the existing access token remains valid until expiry.
8. JWT claim review documented in `EXERCISES.md`.

## Seed accounts

| Role | Mobile | Password |
|---|---|---|
| Customer | `0911000101` | `Customer@123` |
| Restaurant | `0911000102` | `Restaurant@123` |
| Courier | `0911000103` | `Courier@123` |

These are development exercise credentials only.

## Endpoints

### Authentication

- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/logout`

### Protected orders

- `GET /api/v1/orders`
- `POST /api/v1/orders`

Send the access token as:

```text
Authorization: Bearer <access-token>
```

## Exercise 6 rotation test

1. Login and copy the refresh token.
2. Send it to `/api/v1/auth/refresh`.
3. Save the new refresh token.
4. Send the original refresh token again.
5. The original token must be rejected with `401 Unauthorized` because it was revoked during rotation.

The old refresh-token record has `RevokedAtUtc` set and `ReplacedBy` points to the replacement token record.

## Exercise 7 logout test

1. Login.
2. Keep the access token and refresh token.
3. Logout with the refresh token.
4. Call `/api/v1/orders` using the still-valid access token.
5. The request can still succeed until the 15-minute access token expires.

## Middleware order

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

Authentication must run before authorization.

For Exercise 4, deliberately swap them once, observe the protected-request failure, then restore the correct order.

## One commit per exercise

The intended commit messages are listed in `EXERCISES.md`.

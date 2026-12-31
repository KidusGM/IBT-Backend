# AddisEats Day 12 - Authorization

This capstone builds the authorization layer on top of the Day 12 authentication work.

## Day 12 exercises

1. Permission matrix: every API endpoint is listed below with its effective access for anonymous users, customers, restaurants, and couriers.
2. Controller-level `[Authorize]`: API controllers require authentication by default. Genuine public browse endpoints use `[AllowAnonymous]`.
3. Fallback policy: every endpoint without explicit public metadata requires an authenticated user.
4. Menu creation requires `[Authorize(Roles = "Restaurant")]`. A courier token receives `403 Forbidden`.
5. `OrderOwnerHandler` is registered and used through `IAuthorizationService` in `GET /api/v1/orders/{id}`. Customers can read only their own orders.
6. `RestaurantOrderHandler` is registered beside the owner handler. A restaurant can read orders placed with its restaurant. Either valid rule succeeds.
7. `VerifiedRestaurant` combines the `Restaurant` role with the `verified_restaurant=true` claim.
8. Protected endpoints document both `401 Unauthorized` and `403 Forbidden` where both outcomes are possible, and Swagger exposes those responses.

## Permission matrix

| Endpoint | Anonymous | Customer | Restaurant | Courier |
|---|---|---|---|---|
| `POST /api/v1/auth/register` | Allow | Allow | Allow | Allow |
| `POST /api/v1/auth/login` | Allow | Allow | Allow | Allow |
| `POST /api/v1/auth/refresh` | Allow | Allow | Allow | Allow |
| `POST /api/v1/auth/logout` | Allow | Allow | Allow | Allow |
| `GET /api/v1/restaurants` | Allow | Allow | Allow | Allow |
| `GET /api/v1/restaurants/{restaurantId}/menu` | Allow | Allow | Allow | Allow |
| `POST /api/v1/restaurants/{restaurantId}/menu` | `401` | `403` | Allow only for verified owner | `403` |
| `GET /api/v1/orders` | `401` | Own orders | Orders for own restaurant | `403` |
| `GET /api/v1/orders/{id}` | `401` | `200` only when owner, otherwise `403` | `200` only when order belongs to restaurant, otherwise `403` | `403` |
| `POST /api/v1/orders` | `401` | Allow | `403` | `403` |

`FallbackPolicy` means a new endpoint is protected unless it explicitly opts into anonymous access. The authentication endpoints and browse endpoints are deliberately marked `[AllowAnonymous]`.

## Exercise 3 - Fallback policy review

The fallback policy is:

```csharp
options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();
```

Unexpectedly protected endpoints: **none** in the intended API surface.

The following endpoints intentionally remain public:

- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `POST /api/v1/auth/logout`
- `GET /api/v1/restaurants`
- `GET /api/v1/restaurants/{restaurantId}/menu`

Swagger is served by the development Swagger middleware before the endpoint authorization pipeline.

## Exercise 4 - Courier versus menu creation

Menu creation is protected with:

```csharp
[Authorize(Roles = "Restaurant")]
```

It also uses the `VerifiedRestaurant` policy, so a restaurant must have both the role and verification claim.

Test:

1. Login as the courier:
   `0911000103 / Courier@123`
2. Call `POST /api/v1/restaurants/1/menu`.
3. Expected response: **403 Forbidden**.

The request is authenticated, so this is `403`, not `401`.

## Exercise 5 - Customer order ownership

`OrderOwnerHandler` checks the authenticated user's `sub` claim against `Order.CustomerId`.

Two customers should be used:

- Customer A: seeded `0911000101 / Customer@123`
- Customer B: register another customer, for example `0911000111 / Customer@456`

Create an order using Customer A and save its order ID.

Expected authorization test record:

| Caller | Order | Expected response |
|---|---|---|
| Customer A | Customer A's order | `200 OK` |
| Customer B | Customer A's order | `403 Forbidden` |
| Customer B | Customer B's order | `200 OK` |
| Customer A | Customer B's order | `403 Forbidden` |

The important cross-customer results are both **403 Forbidden**.

A missing/invalid access token is different: it produces **401 Unauthorized** before the resource handler runs.

## Exercise 6 - Restaurant order access

`RestaurantOrderHandler` is registered in addition to `OrderOwnerHandler`.

The restaurant token contains:

```text
role = Restaurant
restaurant_id = 1
verified_restaurant = true
```

For an order whose `RestaurantId` is `1`, either of these rules can authorize access:

- the customer owns the order, or
- the restaurant owns the order's restaurant.

The handlers use the same `OrderAccessRequirement`. ASP.NET Core authorization succeeds when the applicable handler calls `context.Succeed(...)`.

Test:

1. Customer creates an order for restaurant `1`.
2. Login as the seeded restaurant.
3. Call `GET /api/v1/orders/{orderId}`.
4. Expected response: `200 OK`.
5. Login as a different restaurant or courier.
6. The unrelated caller receives `403 Forbidden`.

Neither handler overrides the other because each handler only succeeds when its own rule matches.

## Exercise 7 - VerifiedRestaurant policy

The policy is:

```csharp
options.AddPolicy("VerifiedRestaurant", policy =>
{
    policy.RequireRole("Restaurant");
    policy.RequireClaim("verified_restaurant", "true");
});
```

A roles-only attribute cannot express this complete rule because `[Authorize(Roles = "Restaurant")]` can check the role, but it cannot require the additional `verified_restaurant=true` claim. A policy can combine both requirements.

The seeded restaurant satisfies both requirements.

## Exercise 8 - Swagger 401 and 403

The following protected endpoints document the relevant responses:

- `POST /api/v1/restaurants/{restaurantId}/menu`: `401`, `403`, `404`
- `GET /api/v1/orders`: `401`, `403`
- `GET /api/v1/orders/{id}`: `401`, `403`, `404`
- `POST /api/v1/orders`: `401`, `403`

Open Swagger in Development and expand these operations. Both `401 Unauthorized` and `403 Forbidden` are explicitly listed for affected endpoints.

## Seed accounts

| Role | Mobile | Password | Extra authorization |
|---|---|---|---|
| Customer | `0911000101` | `Customer@123` | none |
| Restaurant | `0911000102` | `Restaurant@123` | `restaurant_id=1`, `verified_restaurant=true` |
| Courier | `0911000103` | `Courier@123` | none |

These credentials are for local development exercises only.

## One commit per exercise

Suggested commits:

```text
Day 12 Exercise 1 - Add permission matrix
Day 12 Exercise 2 - Authorize API controllers and public browse endpoints
Day 12 Exercise 3 - Add authenticated fallback policy
Day 12 Exercise 4 - Protect menu creation by restaurant role
Day 12 Exercise 5 - Add order owner authorization handler
Day 12 Exercise 6 - Add restaurant order authorization handler
Day 12 Exercise 7 - Add verified restaurant policy
Day 12 Exercise 8 - Document 401 and 403 responses
```

# Exercise 6 — Trace eight conversions

## Endpoint selected

The supplied project exposes `POST /api/v1/orders` in `Controllers/OrdersController.cs`. The exercise asks for a Module 4 endpoint, but the uploaded ZIP is a later Addis Eats capstone project and does not include the Module 4 API source. This trace therefore uses the closest concrete endpoint available in the supplied code.

The request DTO is `CreateOrderRequest(int RestaurantId)`. The controller requires an authenticated `Customer`, reads the customer ID from JWT claims, calls `OrderService.Create(customerId, request.RestaurantId, totalEtb: 0m)`, and returns HTTP 201 with the created order. The README explains that the current capstone has no line-item/quantity model and uses an in-memory order store.

## Eight-step trace

| Step | Conversion / boundary | What crosses it | What can silently break if careless |
|---|---|---|---|
| 1 | Client object → JSON text | `{ "restaurantId": 7 }` becomes JSON. | A misspelled property such as `resturantId` may be ignored or default to `0` unless unknown fields are rejected. |
| 2 | JSON text → UTF-8 HTTP request bytes | JSON is encoded and sent as the request body with `Content-Type: application/json`. | Wrong encoding or missing content type can cause incorrect parsing or a 415/400 response. |
| 3 | HTTP bytes → ASP.NET model-bound DTO | ASP.NET Core deserializes the body into `CreateOrderRequest`. | A missing/null/zero `restaurantId` can slip through without explicit validation; the DTO currently has no range validation. |
| 4 | HTTP identity → application customer ID | JWT claims are read by `GetUserId()` and parsed as an integer. | Trusting a client-supplied `customerId` instead of the authenticated claim would allow impersonation; malformed/missing claims can throw. |
| 5 | DTO + authenticated identity → service arguments | Controller passes `customerId`, `request.RestaurantId`, and server-selected `totalEtb: 0m` to `OrderService.Create`. | Accepting a client total would enable price tampering; the code intentionally does not accept one. |
| 6 | Service arguments → domain `Order` object | `OrderService` constructs an `Order` with IDs, total, timestamp and status. | Incorrect timezone handling can make `CreatedAtUtc` misleading; status spelling/casing can diverge from the allowed lifecycle. |
| 7 | Domain object → ASP.NET action result | `StatusCode(201, order)` wraps the order as the response body. | Returning an internal entity directly can expose future internal fields or couple the public contract to storage/domain changes. |
| 8 | .NET object → JSON response text → HTTP bytes | ASP.NET serializes the order and sends HTTP 201. | Decimal money formatting/units and timestamp timezone can be misread by clients; use a documented integer-santim and UTC contract for a production API. |

## Important implementation observations

- This endpoint currently returns an `Order` entity, not a dedicated response DTO.
- `Order.TotalEtb` is a decimal in ETB, while the Day 76 exercise contract uses integer santim. These are different representations and should not be conflated.
- `OrderService` is in-memory in the supplied project; this trace does not claim a database conversion or durable persistence step occurs.
- The endpoint's current request accepts only `restaurantId`; it does not yet accept delivery windows, instructions, line items, or client totals.

The exact eight-step labels from Part 4 were not included in the uploaded archive, so this is an implementation-grounded eight-boundary trace rather than a verbatim reproduction of the lesson's framework.

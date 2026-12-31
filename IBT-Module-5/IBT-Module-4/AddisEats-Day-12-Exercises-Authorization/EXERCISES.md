# AddisEats Day 12 Exercises - Authorization

Eight exercises against the capstone. Exercise 5 is the one that matters: it is the difference between believing your API is secure and knowing it. One commit each.

1. Write the permission matrix into your README, filling every cell for your own endpoints rather than copying the one in Part 1.
2. Apply `[Authorize]` at the controller level across the API and `[AllowAnonymous]` to the genuinely public browse endpoints.
3. Add a FallbackPolicy requiring an authenticated user. Record every endpoint that unexpectedly started returning 401 and decide, for each, whether that is correct.
4. Protect menu creation with `[Authorize(Roles = "Restaurant")]`. Call it with a courier token and confirm you receive 403 rather than 401.
5. Write `OrderOwnerHandler`, register it, and use `IAuthorizationService` in `GetOne`. Then log in as two different customers and attempt to read each other's orders. Record both responses.
6. Add a second handler so a restaurant can read orders placed with it, and confirm both rules work without either one interfering with the other.
7. Create a `VerifiedRestaurant` policy chaining a role and a claim, and explain in one line why this could not be an `[Authorize(Roles = ...)]` attribute.
8. Add 401 and 403 to `ProducesResponseType` on every affected endpoint, and confirm both appear in Swagger.

See `README.MD` for the implementation, permission matrix, test cases, and expected authorization results.

# AddisEats Day 16 — WebSockets & Real-Time

Eight exercises against the capstone. Exercise 5 is the one that matters — a hub that lets one customer watch another's order is not finished, however well the rest works. One commit each.

1. Add SignalR, write `OrderHub` with `[Authorize]`, and map it at `/hubs/orders`. Confirm an unauthenticated connection is refused.
2. Configure `OnMessageReceived` to read the token from the query string, scoped to `/hubs` only. Explain in one line why the path check matters.
3. Write `Watch(int orderId)` that joins a group named for the order, and push a status DTO to it from the `OrderStatusChanged` handler.
4. Connect from your Module 3 frontend with `accessTokenFactory` and `withAutomaticReconnect`, and watch a status change appear without a request.
5. Log in as a second customer and invoke `Watch` on the first customer's order. Record what happens, then add the authorization check and record it again.
6. Kill the connection while watching — disable the network briefly — and observe what the client does. Then add the `onreconnected` re-join and repeat.
7. After reconnecting, also refetch the order over HTTP. Describe in one line what you would have missed without that.
8. Write two paragraphs in your README: what breaks if you run two instances of this API, and what the fix is called.

## Implementation notes

The project includes the authenticated hub, hub-only query-token extraction, resource authorization in `Watch`, group broadcasts from the order-status event, a restaurant-only demo status endpoint, and a Module 3 JavaScript connection example. Run the checklist in the README and record actual browser/network observations; those runtime observations cannot be truthfully pre-filled without running your local API and frontend.

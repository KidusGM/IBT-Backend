# AddisEats Day 15 — Email & Notifications

Eight exercises against the capstone. Exercise 6 is the one that matters — retry with an idempotency key is what stops a customer receiving three confirmations. One commit each.

1. Write the notification matrix into your README, filling every cell for the events your API actually raises.
2. Write `IEmailSender` with an `EmailMessage` record requiring both bodies, and a `FileEmailSender` writing `.eml` files to a gitignored outbox.
3. Add an order-confirmed template in HTML and plain text with placeholders, and render it for a seeded customer.
4. Seed a customer whose name contains an HTML tag. Render the template, inspect the output, and add HTML encoding until it is safe.
5. Format the total as ETB to two decimals and convert the placed-on time from UTC to Addis local time. Confirm both in the generated `.eml`.
6. Implement retry with exponential backoff and an idempotency key. Simulate a timeout on the first two attempts and confirm exactly one message is produced.
7. Raise an `OrderPlaced` event from the order service and handle it outside that service. Confirm `OrderService` no longer mentions email at all.
8. Write the SMS body for order-confirmed, count the characters, and state in one line what happens to that count in Amharic.

## Implementation notes

The code in this project implements all eight exercises. The email sender is a local file adapter, not an SMTP provider. The retry fault injection is deliberately enabled for this learning exercise: first and second attempts time out; the third writes the single idempotent `.eml`. The seeded notification profile is customer ID 1.

# Exercise 5 — Justify one denormalization

## Deliberate duplicate: `orders.total_santim`

`orders.total_santim` is a deliberate stored summary of the order's line-item totals and applicable charges/discounts. The authoritative detail is the set of `order_items` plus the immutable pricing/discount/tax inputs captured for the order. The summary is duplicated on the order row to serve the common read path:

`GET /api/v1/orders/{orderId}` → fetch the order header and display its total without aggregating every line item on every read.

## Keeping the copy correct

- Calculate the total on the server from trusted menu prices and order quantities; never accept a client-supplied total as authoritative.
- In one database transaction, write the order items and the computed `orders.total_santim`.
- If an order is editable, recalculate the total in the same transaction whenever an item, quantity, discount, delivery fee, or tax input changes.
- Use a database constraint/trigger only if the total formula is fully represented in relational data; otherwise keep one transactional application service as the writer and add reconciliation tests.
- Preserve a price snapshot on each order item so later menu-price changes do not rewrite historical order totals.

The `orders.total_santim` value is a read-optimized projection; order-line snapshots and the recorded charges/discounts are the source inputs used to verify it. Reconciliation can compare the stored total with a fresh calculation and report discrepancies.

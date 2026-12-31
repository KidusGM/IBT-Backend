# Exercise 6 — Pick the isolation level

| Scenario | Chosen level | Why |
|---|---|---|
| Courier marks an order delivered | `READ COMMITTED` plus a conditional state-transition update (or `SERIALIZABLE` if multiple related invariants must be checked) | The update should succeed only if the current status is an allowed predecessor, preventing two concurrent actors from independently completing the same transition. |
| Dashboard sums yesterday's totals | `REPEATABLE READ` for a consistent multi-query dashboard snapshot; `READ COMMITTED` may be sufficient for a single aggregate query | A dashboard should not combine totals from different committed snapshots across several queries. A single SQL aggregate statement already sees one statement snapshot under PostgreSQL `READ COMMITTED`. |
| Decrementing the last portion of doro wat | `SERIALIZABLE` or an atomic conditional update | Inventory must never become negative. `UPDATE menu_items SET portions_available = portions_available - 1 WHERE menu_item_id = $1 AND portions_available > 0 RETURNING portions_available` is an atomic guard; use `SERIALIZABLE` when the decision spans multiple rows or predicates. Retry serialization failures. |
| Customer views their own order history | `READ COMMITTED` | A normal read can tolerate newly committed orders appearing on a subsequent refresh; use authorization filtering by authenticated customer ID in the query, not a client-supplied customer ID. |

## Practical notes

- PostgreSQL `READ COMMITTED` gives each statement a fresh snapshot; two statements in one transaction can see different committed data.
- `REPEATABLE READ` gives a stable transaction snapshot, but applications must still handle serialization/update conflicts where applicable.
- `SERIALIZABLE` offers the strongest isolation but may abort transactions that must be retried.
- Isolation does not replace authorization, constraints, or conditional updates. For a delivery status change, enforce a valid transition in the `WHERE` clause and check that exactly one row was updated.

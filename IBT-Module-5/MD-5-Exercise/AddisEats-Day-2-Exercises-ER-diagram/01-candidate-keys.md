# Exercise 1 — Name the keys

The six core Addis Eats relations are `customers`, `restaurants`, `menu_items`, `orders`, `order_items`, and `payments`. Candidate keys are minimal attribute sets that uniquely identify a row. A candidate key is not merely a column that happens to be unique in the current sample data.

| Relation | Candidate key(s) | Chosen primary key | Reason |
|---|---|---|---|
| `customers` | `{customer_id}`; `{mobile_number}` when present and globally unique | `customer_id` | A mobile number can change or be reassigned, while the surrogate ID remains stable across profile changes. |
| `restaurants` | `{restaurant_id}`; `{registration_number}` if legally assigned and unique | `restaurant_id` | The internal ID is stable even if a restaurant changes its public or legal registration details. |
| `menu_items` | `{menu_item_id}`; `{restaurant_id, item_name}` only if the business enforces unique names per restaurant | `menu_item_id` | Names are not reliable identifiers because spelling, language, and menu naming can change. |
| `orders` | `{order_id}`; `{order_number}` if generated globally and guaranteed unique | `order_id` | A stable generated ID is compact for foreign keys and does not expose business-facing numbering rules. |
| `order_items` | `{order_item_id}`; `{order_id, line_number}` | `order_item_id` | A surrogate key makes references to a specific line straightforward even if line ordering changes; `UNIQUE(order_id, line_number)` still enforces the natural line identity. |
| `payments` | `{payment_id}`; `{provider, provider_reference}` when provider references are unique within a provider | `payment_id` | Provider references can have provider-specific length and uniqueness rules; keep them as a candidate key with a unique constraint. |

## Constraints to implement

- `customers.mobile_number`: `UNIQUE` when non-null; normalize to one canonical international format before storage.
- `restaurants.registration_number`: `UNIQUE` when non-null, scoped globally only if the issuing authority guarantees global uniqueness.
- `menu_items`: `UNIQUE(restaurant_id, item_name)` is optional and should not be added if restaurants may legitimately repeat names or offer variants.
- `orders.order_number`: `UNIQUE` if the application exposes it as a business identifier.
- `order_items`: `UNIQUE(order_id, line_number)`.
- `payments`: `UNIQUE(provider, provider_reference)` where provider reference is present.

**Surrogate-key justification:** `customers.customer_id` is preferred over `mobile_number`. A phone number is mutable, can be recycled by a telecom operator, and is an authentication/contact attribute rather than a permanent identity. The surrogate key keeps foreign keys stable when the customer updates their phone number.

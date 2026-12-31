# Exercise 2 — Diagnose and normalize delivery tracking

Given relation:

`tracking(order_id, courier_name, courier_phone, event_at, status, area_name, area_code)`

## Functional dependencies and violations

Assumptions: an order can have many tracking events; each event is identified by `(order_id, event_at)` in this simplified exercise; a courier phone identifies a courier; and an area code identifies one area name.

| Functional dependency | Explanation |
|---|---|
| `(order_id, event_at) → status, courier_phone, area_code` | An event for an order records the status and the courier/area associated with that event. |
| `courier_phone → courier_name` | A courier's phone determines the courier's name. |
| `area_code → area_name` | An area code determines the area's name. |

### 1NF

The relation is in 1NF only if every attribute contains one atomic value. If `courier_phone` stores multiple phone numbers, or a field stores a list of statuses/locations, it violates 1NF. The stated columns can be atomic, so no 1NF violation is implied by the given relation alone.

### 2NF

The candidate key is `(order_id, event_at)`. If `courier_name` and `courier_phone` are courier attributes determined by a courier identifier/phone rather than by the whole event key, storing them in each tracking row creates a partial/indirect dependency problem. More precisely, the supplied relation does not include `courier_id`; the courier details should be moved to a courier relation and the event should reference the courier. If the event key is composite, attributes dependent on only one component would violate 2NF; the exercise data does not establish such a dependency directly, so do not assert a partial dependency without that evidence.

### 3NF

There are transitive dependencies:
- `(order_id, event_at) → courier_phone → courier_name`
- `(order_id, event_at) → area_code → area_name`

Therefore `courier_name` and `area_name` should not be stored in the event relation. They are determined by courier and area identifiers, not directly by the event key.

## 3NF relation list

1. `couriers(courier_id PK, courier_name, courier_phone UNIQUE)`
2. `delivery_areas(area_code PK, area_name)`
3. `delivery_tracking(tracking_id PK, order_id FK, courier_id FK NULL, event_at, status, area_code FK NULL)`

Recommended constraints:
- `delivery_tracking.order_id` references `orders(order_id)`.
- `delivery_tracking.courier_id` references `couriers(courier_id)`.
- `delivery_tracking.area_code` references `delivery_areas(area_code)`.
- `UNIQUE(order_id, event_at)` only if the system guarantees at most one event per order at a timestamp; otherwise use `tracking_id` and allow multiple same-time events.
- `status` must be constrained to the canonical lifecycle values defined by the application.

**Delete rules:** use `RESTRICT` for deleting couriers and areas that are referenced by tracking history; use `CASCADE` only for deleting a test/ephemeral parent whose child history has no retention requirement. For real delivery audit history, prefer soft deletion or `RESTRICT` so historical events remain explainable.

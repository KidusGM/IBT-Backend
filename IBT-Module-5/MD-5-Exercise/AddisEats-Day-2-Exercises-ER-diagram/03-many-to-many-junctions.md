# Exercise 3 — Resolve two many-to-many relationships

## Courier ↔ order assignment

A courier can be assigned to many orders, and an order can be assigned to different couriers over time. Model this as an assignment-history junction table:

```sql
CREATE TABLE order_courier_assignments (
    assignment_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    order_id BIGINT NOT NULL REFERENCES orders(order_id) ON DELETE RESTRICT,
    courier_id BIGINT NOT NULL REFERENCES couriers(courier_id) ON DELETE RESTRICT,
    assigned_at TIMESTAMPTZ NOT NULL,
    unassigned_at TIMESTAMPTZ NULL,
    assignment_status TEXT NOT NULL
        CHECK (assignment_status IN ('assigned', 'accepted', 'rejected', 'completed', 'cancelled')),
    assigned_by BIGINT NULL REFERENCES customers(customer_id) ON DELETE SET NULL,
    CHECK (unassigned_at IS NULL OR unassigned_at >= assigned_at)
);
```

The pairing-specific attributes are `assigned_at`, `unassigned_at`, `assignment_status`, and `assigned_by`. They describe an assignment episode, not the courier or the order in isolation. A partial unique index should enforce at most one active assignment per order:

```sql
CREATE UNIQUE INDEX ux_order_one_active_courier
ON order_courier_assignments(order_id)
WHERE unassigned_at IS NULL
  AND assignment_status IN ('assigned', 'accepted');
```

If the product allows more than one courier simultaneously (for example, a handoff team), remove that index and define the business rule explicitly.

## Restaurant ↔ promotion

A restaurant can participate in many promotions, and a promotion can run at many restaurants:

```sql
CREATE TABLE promotions (
    promotion_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    promotion_code TEXT NOT NULL UNIQUE,
    title TEXT NOT NULL,
    starts_at TIMESTAMPTZ NOT NULL,
    ends_at TIMESTAMPTZ NOT NULL,
    CHECK (ends_at > starts_at)
);

CREATE TABLE restaurant_promotions (
    restaurant_id BIGINT NOT NULL REFERENCES restaurants(restaurant_id) ON DELETE RESTRICT,
    promotion_id BIGINT NOT NULL REFERENCES promotions(promotion_id) ON DELETE RESTRICT,
    restaurant_discount_percent NUMERIC(5,2) NOT NULL
        CHECK (restaurant_discount_percent > 0 AND restaurant_discount_percent <= 100),
    restaurant_starts_at TIMESTAMPTZ NULL,
    restaurant_ends_at TIMESTAMPTZ NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    PRIMARY KEY (restaurant_id, promotion_id),
    CHECK (
        restaurant_starts_at IS NULL OR restaurant_ends_at IS NULL
        OR restaurant_ends_at > restaurant_starts_at
    )
);
```

The pairing-specific attributes are the restaurant-specific discount, optional restaurant-specific start/end overrides, and `is_active`. They belong to the participation of one restaurant in one promotion, not to every restaurant or to the global promotion definition.

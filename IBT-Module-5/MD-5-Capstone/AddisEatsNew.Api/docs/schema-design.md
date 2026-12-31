# Addis Eats Relational Schema Design

**Status:** Day 77 design proposal for the PostgreSQL implementation on Day 78.  
**Scope:** Addis Eats restaurant discovery, menu browsing, customer ordering, order notes, and payment recording. This document is the source of truth for the first relational migration.

## Design decisions and scope

The schema is normalized to 3NF. It separates account identity, customer contact identity, restaurants, menu classification, menu items, orders, order lines, payments, and order notes. Surrogate integer primary keys are used consistently because they are compact, stable, and independent of mutable business attributes such as names and phone numbers. Natural identifiers remain protected with `UNIQUE` constraints where appropriate.

The current `POST /api/v1/orders` contract accepts one `menuItemId`, `quantity`, `customerName`, `customerPhone`, `deliveryAddress`, `paymentMethod`, and `totalAmountSantim`. The relational design uses `order_items` so the database can support multiple lines in a future API version. Version 1 creates exactly one `order_items` row per order. The customer fields are accepted as guest checkout details; `customer_id` is nullable so an order can be placed without an account. If the phone matches a registered customer, the service may associate that customer, but the order-time contact and delivery details remain immutable snapshots.

`totalAmountSantim` remains the API field name. At persistence time the server must calculate/verify the amount from the order-line price snapshots and applicable tax/fees; it must not trust a client-supplied total as authoritative. The amount stored on `orders` is the immutable charged-total snapshot for that order. All monetary columns are integer santim in ETB; no floating-point or decimal currency columns are used.

## ER diagram (crow's-foot notation)

The standalone Mermaid source is [`er-diagram.mmd`](er-diagram.mmd). The same diagram is embedded below for GitHub rendering.

```mermaid
erDiagram
    USERS ||--o{ RESTAURANTS : owns
    USERS ||--o| CUSTOMERS : has_customer_profile
    CUSTOMERS o|--o{ ORDERS : places
    RESTAURANTS ||--o{ MENU_ITEMS : offers
    MENU_CATEGORIES ||--o{ MENU_ITEMS : classifies
    RESTAURANTS ||--o{ ORDERS : receives
    ORDERS ||--|{ ORDER_ITEMS : contains
    MENU_ITEMS ||--o{ ORDER_ITEMS : selected_as
    ORDERS ||--o| PAYMENTS : has
    ORDERS ||--o{ ORDER_SPECIAL_INSTRUCTIONS : records
```

**Reading the endpoints:** `||` means exactly one; `o|` means zero or one; `o{` means zero or many; `|{` means one or many. Thus every restaurant has exactly one owner account, while an owner account may own zero or many restaurants. A user account may have zero or one customer profile; a customer profile belongs to exactly one user. An order may be guest/anonymous (`customer_id` is null) or belong to one customer. Every order belongs to exactly one restaurant and has one or more order lines. An order may have no payment yet or one payment record. Each note belongs to exactly one order; an order may have zero to five notes.

## Relations (3NF)

Notation: **PK** = primary key; **FK** = foreign key; **UQ** = unique. PostgreSQL types are shown. All primary keys are generated identity integers and are never reused.

### 1. `users`

`users(id PK, full_name, phone UQ, password_hash, role, created_at_utc)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `full_name varchar(100) NOT NULL`
- `phone varchar(10) NOT NULL UNIQUE`
- `password_hash text NOT NULL`
- `role varchar(20) NOT NULL DEFAULT 'CUSTOMER'`
- `created_at_utc timestamptz NOT NULL DEFAULT now()`
- CHECKs: `char_length(btrim(full_name)) BETWEEN 1 AND 100`; `phone ~ '^(09|07)[0-9]{8}$'`; `role IN ('CUSTOMER','RESTAURANT_OWNER','ADMIN')`.
- Delete rules: `users -> restaurants: RESTRICT` (an owner account cannot be physically deleted while it owns a restaurant; transfer ownership first); `users -> customers: CASCADE` (the customer profile is dependent on the account; historical orders survive with `customer_id` set null and checkout snapshots retained).

### 2. `customers`

`customers(id PK, user_id FK UQ, created_at_utc)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `user_id integer NOT NULL UNIQUE REFERENCES users(id) ON DELETE CASCADE`
- `created_at_utc timestamptz NOT NULL DEFAULT now()`
- CHECKs: none required; `user_id` is non-null and unique, and the FK guarantees an existing account. Customer name and phone are maintained once on `users`, not copied into this profile table.
- Delete rules: `customers -> orders: SET NULL` (preserve the order and its checkout snapshots if the customer profile is erased); `users -> customers: CASCADE` (the customer profile is a dependent account role/profile, not an independent identity).

### 3. `restaurants`

`restaurants(id PK, owner_user_id FK, name, address, phone, is_active, owner_address, image_url, created_at_utc)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `owner_user_id integer NOT NULL REFERENCES users(id) ON DELETE RESTRICT`
- `name varchar(120) NOT NULL`
- `address varchar(240) NOT NULL`
- `phone varchar(20) NOT NULL`
- `is_active boolean NOT NULL DEFAULT true`
- `owner_address varchar(240) NULL`
- `image_url text NULL`
- `created_at_utc timestamptz NOT NULL DEFAULT now()`
- CHECKs: `char_length(btrim(name)) BETWEEN 1 AND 120`; `char_length(btrim(address)) BETWEEN 1 AND 240`; `char_length(btrim(phone)) BETWEEN 7 AND 20`; `owner_address IS NULL OR char_length(btrim(owner_address)) BETWEEN 1 AND 240`; `image_url IS NULL OR length(btrim(image_url)) > 0`.
- Delete rules: `restaurants -> menu_items: RESTRICT` (do not remove a restaurant while its menu catalogue is referenced); `restaurants -> orders: RESTRICT` (retain order history and financial records; deactivate instead).

### 4. `menu_categories`

`menu_categories(id PK, name UQ)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `name varchar(60) NOT NULL UNIQUE`
- CHECK: `char_length(btrim(name)) BETWEEN 1 AND 60`.
- Delete rules: `menu_categories -> menu_items: RESTRICT` (a category in use cannot be removed; reassign menu items first).

### 5. `menu_items`

`menu_items(id PK, restaurant_id FK, category_id FK, name, description, price_santim, currency, is_available, created_at_utc)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `restaurant_id integer NOT NULL REFERENCES restaurants(id) ON DELETE RESTRICT`
- `category_id integer NOT NULL REFERENCES menu_categories(id) ON DELETE RESTRICT`
- `name varchar(120) NOT NULL`
- `description text NULL`
- `price_santim integer NOT NULL`
- `currency char(3) NOT NULL DEFAULT 'ETB'`
- `is_available boolean NOT NULL DEFAULT true`
- `created_at_utc timestamptz NOT NULL DEFAULT now()`
- CHECKs: `char_length(btrim(name)) BETWEEN 1 AND 120`; `description IS NULL OR char_length(description) <= 1000`; `price_santim BETWEEN 1 AND 100000000`; `currency = 'ETB'`.
- Delete rules: `menu_items -> order_items: RESTRICT` (historical order lines must retain their referenced catalogue item; mark the item unavailable instead); `restaurants/categories -> menu_items: RESTRICT` as above.

### 6. `orders`

`orders(id PK, customer_id FK NULL, restaurant_id FK, customer_name_snapshot, customer_phone_snapshot, delivery_address_snapshot, placed_at_utc, status, total_amount_santim, currency)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `customer_id integer NULL REFERENCES customers(id) ON DELETE SET NULL`
- `restaurant_id integer NOT NULL REFERENCES restaurants(id) ON DELETE RESTRICT`
- `customer_name_snapshot varchar(100) NOT NULL`
- `customer_phone_snapshot varchar(10) NOT NULL`
- `delivery_address_snapshot varchar(240) NOT NULL`
- `placed_at_utc timestamptz NOT NULL DEFAULT now()`
- `status varchar(24) NOT NULL DEFAULT 'PENDING'`
- `total_amount_santim integer NOT NULL`
- `currency char(3) NOT NULL DEFAULT 'ETB'`
- CHECKs: `char_length(btrim(customer_name_snapshot)) BETWEEN 1 AND 100`; `customer_phone_snapshot ~ '^(09|07)[0-9]{8}$'`; `char_length(btrim(delivery_address_snapshot)) BETWEEN 5 AND 240`; `status IN ('PENDING','CONFIRMED','PREPARING','READY','OUT_FOR_DELIVERY','DELIVERED','CANCELLED')`; `total_amount_santim BETWEEN 1 AND 100000000`; `currency = 'ETB'`.
- Delete rules: `customers -> orders: SET NULL` (keep the order and its snapshots); `restaurants -> orders: RESTRICT` (orders are business/financial history and must not be cascade-deleted).

### 7. `order_items`

`order_items(id PK, order_id FK, menu_item_id FK, menu_item_name_snapshot, quantity, unit_price_santim, line_total_santim)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `order_id integer NOT NULL REFERENCES orders(id) ON DELETE CASCADE`
- `menu_item_id integer NOT NULL REFERENCES menu_items(id) ON DELETE RESTRICT`
- `menu_item_name_snapshot varchar(120) NOT NULL`
- `quantity integer NOT NULL`
- `unit_price_santim integer NOT NULL`
- `line_total_santim integer NOT NULL`
- CHECKs: `char_length(btrim(menu_item_name_snapshot)) BETWEEN 1 AND 120`; `quantity BETWEEN 1 AND 50`; `unit_price_santim BETWEEN 1 AND 100000000`; `line_total_santim = quantity * unit_price_santim`.
- Delete rules: `orders -> order_items: CASCADE` (order lines have no independent meaning outside their order; order deletion is separately restricted by payment/history policy); `menu_items -> order_items: RESTRICT` (keep historical references and snapshots).

### 8. `payments`

`payments(id PK, order_id FK UQ, method, status, amount_santim, currency, provider_reference NULL, paid_at_utc NULL, created_at_utc)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `order_id integer NOT NULL UNIQUE REFERENCES orders(id) ON DELETE RESTRICT`
- `method varchar(12) NOT NULL`
- `status varchar(16) NOT NULL DEFAULT 'PENDING'`
- `amount_santim integer NOT NULL`
- `currency char(3) NOT NULL DEFAULT 'ETB'`
- `provider_reference varchar(120) NULL UNIQUE`
- `paid_at_utc timestamptz NULL`
- `created_at_utc timestamptz NOT NULL DEFAULT now()`
- CHECKs: `method IN ('CASH','TELEBIRR','CARD')`; `status IN ('PENDING','PAID','FAILED','REFUNDED')`; `amount_santim BETWEEN 1 AND 100000000`; `currency = 'ETB'`; `provider_reference IS NULL OR char_length(btrim(provider_reference)) BETWEEN 1 AND 120`; `(status <> 'PAID' OR paid_at_utc IS NOT NULL)`.
- Delete rules: `orders -> payments: RESTRICT` (a payment/attempt is financial evidence and must not disappear when an order is deleted; retain or reverse it instead).

### 9. `order_special_instructions`

`order_special_instructions(id PK, order_id FK, instruction, position)`

- `id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY`
- `order_id integer NOT NULL REFERENCES orders(id) ON DELETE CASCADE`
- `instruction varchar(240) NOT NULL`
- `position smallint NOT NULL`
- `UNIQUE(order_id, position)`
- CHECKs: `char_length(btrim(instruction)) BETWEEN 1 AND 240`; `position BETWEEN 1 AND 5`.
- Delete rules: `orders -> order_special_instructions: CASCADE` (notes are dependent child data and have no meaning without their order).

## Delete-rule summary

| Parent -> child | Rule | Reason |
|---|---|---|
| `users -> restaurants` | RESTRICT | Transfer restaurant ownership before removing an owner account. |
| `users -> customers` | CASCADE | Remove the dependent customer profile with its account; historical orders are retained with `customer_id` set null. |
| `customers -> orders` | SET NULL | Preserve order history and checkout snapshots. |
| `restaurants -> menu_items` | RESTRICT | Retain catalogue references; deactivate instead. |
| `restaurants -> orders` | RESTRICT | Preserve restaurant and financial history. |
| `menu_categories -> menu_items` | RESTRICT | Reassign items before removing a category. |
| `menu_items -> order_items` | RESTRICT | Preserve historical product references. |
| `orders -> order_items` | CASCADE | Order lines are dependent on their order. |
| `orders -> payments` | RESTRICT | Preserve payment evidence. |
| `orders -> order_special_instructions` | CASCADE | Notes have no independent meaning. |

## Canonical forms (Day 76 API contract)

These database constraints mirror the six canonical API forms in [`api-standard.md`](api-standard.md). They must be applied consistently at the API boundary and in PostgreSQL.

| Concept | Canonical form | Database enforcement |
|---|---|---|
| Identifier | Positive JSON integer; stable IDs are not reused | `GENERATED ... AS IDENTITY` integer PKs; all FK references point to those keys. |
| Money | Integer santim; ETB currency | `integer` columns with positive bounded CHECKs; `currency = 'ETB'`; no decimal money columns. |
| Timestamp | ISO-8601 UTC, `Z` on the wire | `timestamptz` stored as an instant; API serializer must emit UTC with `Z`. |
| Ethiopian mobile | Ten local digits beginning `09` or `07` | `^(09|07)[0-9]{8}$` CHECK on customer/user/order snapshot phone fields. |
| Quantity | Integer 1–50 inclusive | `quantity BETWEEN 1 AND 50`. |
| Payment method | `CASH`, `TELEBIRR`, or `CARD` | `method IN ('CASH','TELEBIRR','CARD')`. |

The API contract also rejects unknown JSON properties and caps `specialInstructions` at five; the relational representation enforces the note count through positions 1–5 and `UNIQUE(order_id, position)`. The application must additionally reject a sixth note before insert (or use a deferred constraint trigger if database-only enforcement is required).

## Deliberate denormalization and authoritative copies

Only values needed to preserve what the customer agreed to at checkout are duplicated. Each duplicate is a snapshot, not a second live source of truth.

| Duplicated value | Authoritative source | Snapshot location | What keeps it correct |
|---|---|---|---|
| Customer name and phone | `users.full_name` and `users.phone` when a registered customer is linked; otherwise the checkout request is the source for that guest order | `orders.customer_name_snapshot`, `orders.customer_phone_snapshot` | Copy once at order placement; never update old orders when a profile changes. The API validates the same Day 76 mobile pattern. |
| Delivery address | Address supplied and confirmed at checkout (a future customer-address book may be the reusable source) | `orders.delivery_address_snapshot` | Copy the exact selected address at placement; later profile/address edits do not rewrite prior deliveries. |
| Menu item name | `menu_items.name` at the time the order is placed | `order_items.menu_item_name_snapshot` | Copy on order-line creation; catalogue renames do not rewrite receipts. `menu_item_id` remains the FK to the catalogue row. |
| Unit price | `menu_items.price_santim` at the time the order is placed | `order_items.unit_price_santim` | Copy the current server-side price into the order line; never recalculate old orders from today's menu price. |
| Line total | `quantity * unit_price_santim` | `order_items.line_total_santim` | CHECK enforces exact multiplication. It is retained to make receipts/reporting explicit. |
| Charged order total | Sum of order-line totals plus any explicitly modelled tax/fees/discounts; in this first version the applicable total is computed by the order service | `orders.total_amount_santim` | Calculate on the server in the same transaction as order lines; compare with the submitted API `totalAmountSantim` and reject a mismatch. Do not allow clients to set the persisted total directly. |

`PriceWithVATSantim` in the current `MenuItem` model is a derived value (15% VAT rounded to a whole santim), not an independently editable price. The database should store the base `price_santim`; VAT-inclusive values should be calculated by a single documented server-side pricing rule. If VAT rates change over time, add a tax-rate/version snapshot to order lines before introducing configurable rates; do not silently reinterpret historical orders.

## Migration notes for Day 78

1. Create tables in FK dependency order: `users`, `customers`, `restaurants`, `menu_categories`, `menu_items`, `orders`, `order_items`, `payments`, `order_special_instructions`.
2. Seed the menu categories used by the current in-memory menu (`Food`, `Dessert`, `Main Dish`, `Side Dish`) before inserting menu items.
3. Use one database transaction to insert an order, its order line(s), and its special-instruction rows; calculate totals on the server and commit them together.
4. Version 1 creates one order line because the existing API request contains one `menuItemId`; the table design is already normalized for multiple lines later.
5. Use soft deactivation (`is_active` / `is_available`) rather than deleting restaurants or menu items referenced by orders.
6. `timestamptz` stores an absolute instant. Set the PostgreSQL session timezone to UTC for operational consistency and serialize timestamps as ISO-8601 UTC with a trailing `Z` in API responses.

This document is sufficient to create the first PostgreSQL DDL migration without inferring missing keys, relationships, delete behavior, or validation rules.

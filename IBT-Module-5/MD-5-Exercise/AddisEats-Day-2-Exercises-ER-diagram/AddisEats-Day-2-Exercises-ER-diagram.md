# AddisEats-Day-2-Exercises-ER-diagram

**Day 77 — Keys, normalization, relationships, ER diagram, denormalization, and isolation**

This project preserves the existing Addis Eats API and Day 76 exercise work. The six Day 77 exercises are documented directly in this project folder:

1. [Name the keys](01-candidate-keys.md)
2. [Normalize delivery tracking](02-delivery-tracking-3nf.md)
3. [Resolve many-to-many relationships](03-many-to-many-junctions.md)
4. [Draw the crow's-foot ER diagram](04-er-diagram.md)
5. [Justify one denormalization](05-denormalization.md)
6. [Choose transaction isolation levels](06-isolation-levels.md)

The diagram source is [addis-eats-day2-er-diagram.mmd](addis-eats-day2-er-diagram.mmd).

## Design scope and assumptions

The six core relations used here are `customers`, `restaurants`, `menu_items`, `orders`, `order_items`, and `payments`. The supplied API source has `User`, `Restaurant`, `MenuItem`, and `Order` models, but it does not provide a complete relational database schema for all six relations. The remaining relation details are therefore proposed relational design, not claims about an existing migration.

All monetary values use integer minor units (santim), timestamps are stored as UTC instants, and identifiers are stable surrogate keys unless a natural key is explicitly justified. PostgreSQL is the target relational store.

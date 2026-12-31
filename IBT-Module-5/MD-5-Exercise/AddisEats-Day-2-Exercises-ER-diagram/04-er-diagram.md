# Exercise 4 — Crow's-foot ER diagram

The diagram contains the six core relations plus `couriers`, and includes the two many-to-many junction relations. The crow's-foot endpoints express both cardinality and optionality.

## Relationship sentences

1. **Customer — Order:** A customer may place zero or many orders. Each order must belong to exactly one customer.
2. **Restaurant — Menu item:** A restaurant may list zero or many menu items. Each menu item must belong to exactly one restaurant.
3. **Restaurant — Order:** A restaurant may receive zero or many orders. Each order must be placed with exactly one restaurant.
4. **Order — Order item:** An order must contain one or many order items once submitted. Each order item belongs to exactly one order.
5. **Menu item — Order item:** A menu item may appear in zero or many order items. Each order item references exactly one menu item.
6. **Order — Payment:** An order may have zero or many payment attempts/records. Each payment record belongs to exactly one order.
7. **Courier — Order courier assignment:** A courier may have zero or many assignment records. Each assignment record refers to exactly one courier.
8. **Order — Order courier assignment:** An order may have zero or many assignment records over its lifecycle. Each assignment record refers to exactly one order.
9. **Restaurant — Restaurant promotion:** A restaurant may have zero or many promotion-participation records. Each participation record belongs to exactly one restaurant.
10. **Promotion — Restaurant promotion:** A promotion may be used by zero or many restaurants. Each participation record belongs to exactly one promotion.

## Diagram source

See [addis-eats-day2-er-diagram.mmd](addis-eats-day2-er-diagram.mmd). It is Mermaid `erDiagram` source and can be rendered by Mermaid-compatible Markdown viewers.

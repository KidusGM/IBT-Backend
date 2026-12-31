# Exercise 1 — Classify ten datasets

| Dataset | Classification | Module 5 store | Justification |
|---|---|---|---|
| Order totals | Structured | PostgreSQL relational tables (`orders.total_santim`) | The amount is a typed numeric value with a defined currency unit and belongs to an order row. |
| A dish photograph | Unstructured | Object storage; keep its object key and metadata in PostgreSQL | Image bytes do not have a fixed relational shape, while the database can store the stable URL/key and menu-item relationship. |
| A courier GPS trail | Structured (time-series/geospatial records) | Append-only location/event store or PostgreSQL with PostGIS/time partitioning | Each point has predictable latitude, longitude, timestamp and courier identity, so it can be queried as typed records. |
| Restaurant opening hours | Structured | PostgreSQL relational tables | Days, opening times, closing times and exceptions have known fields and need reliable filtering. |
| A support-call recording | Unstructured | Object storage; transcript and searchable metadata in a document/search store | The recording is binary audio, not a fixed set of relational attributes. |
| A TeleBirr settlement report | Semi-structured | Keep the original report in object storage; parse normalized settlement rows into PostgreSQL | The delivered file has a repeatable report structure but is still an external document whose raw form should be retained for audit. |
| Customer addresses | Structured | PostgreSQL relational tables | Address components such as customer ID, city, sub-city, woreda and delivery instructions can be represented as typed fields. |
| A scanned CBE slip | Unstructured | Object storage; OCR output and payment references in PostgreSQL | The scan is an image/PDF, while extracted amount, date and reference become structured payment evidence. |
| Delivery status events | Structured | Append-only event store / event log, with current status projection in PostgreSQL | Each event has a known order ID, status, timestamp and actor and should remain in sequence for audit. |
| Menu prices | Structured | PostgreSQL relational tables (`menu_items.price_santim`) | Prices are typed integer minor-unit values linked to menu items and must support exact comparisons and calculations. |

**Rule used:** classify the data by its intrinsic shape, not by the file extension. A PDF report can contain semi-structured data, and an image remains unstructured even if its metadata is stored in a table. The names of the Module 5 stores above are practical store assignments; the supplied ZIP did not include the Part 1 store glossary, so terminology may need to be aligned to the course's exact labels.

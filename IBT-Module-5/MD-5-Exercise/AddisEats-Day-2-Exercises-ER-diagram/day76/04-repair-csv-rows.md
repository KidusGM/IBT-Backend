# Exercise 4 — Repair three CSV rows

Assumed column order: `menu_item_name,description,price_santim,area`. The input contains spacing and quoting issues; the third row has an extra empty field.

| Original row | What is wrong | Corrected CSV line | Naive split-on-comma result (illustrative) |
|---|---|---|---|
| `Kitfo, "Leb Leb",41000,Bole` | There is whitespace between the delimiter and the opening quote. A strict CSV reader may treat that quote as ordinary text unless whitespace trimming is enabled. | `Kitfo,"Leb Leb",41000,Bole` | `[`"Kitfo"`, `" "Leb Leb""`, `"41000"`, `"Bole"`]` — four pieces, but the second retains quote characters and leading space. |
| `shiro,Shiro "no butter",18000,Piassa` | The quote characters inside the description are not escaped as CSV quotes. | `Shiro,"Shiro ""no butter""",18000,Piassa` | `[`"shiro"`, `"Shiro \"no butter\""`, `"18000"`, `"Piassa"`]` — four pieces, but the embedded quotes are not interpreted as a quoted field. |
| `tibs,Tibsspecial,28500,,Bole` | The row has five fields instead of four because of an extra empty field; the name/description also need consistent capitalization and spacing. | `Tibs,Tibs special,28500,Bole` | `[`"tibs"`, `"Tibsspecial"`, `"28500"`, `""`, `"Bole"`]` — five pieces, shifting `Bole` into the wrong column. |

A naive `split(',')` is not a CSV parser: it does not understand quoted fields, escaped quotes, embedded commas, or field counts. Use a standards-compliant CSV reader and validate the expected four-column header/shape.

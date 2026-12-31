# Addis Eats API Standard

## Data contract

All request and response bodies are UTF-8 JSON unless an endpoint explicitly documents another representation. JSON property names use `camelCase`. Unknown request properties are rejected. The create-order contract is defined by [`../order.schema.json`](../order.schema.json).

### Canonical forms

| Concept | Canonical form | Addis Eats example / rule |
|---|---|---|
| Identifier | Positive JSON integer; stable resource IDs are never reused | `restaurantId: 1`, `menuItemId: 1`; IDs are not numeric strings |
| Money | Integer santim, with the field name ending in `Santim`; currency is ETB | `totalAmountSantim: 2415` means ETB 24.15; never send a JSON decimal |
| Timestamp | ISO-8601 UTC date-time with a `Z` suffix | `createdAtUtc: "2026-12-31T08:22:41Z"`; responses must not emit local time or an offset |
| Ethiopian mobile number | Ten digits in local format, beginning with `09` or `07`; no spaces or punctuation | `customerPhone: "0912345678"` |
| Quantity | Positive JSON integer, bounded by the operation | `quantity: 2`; create-order accepts 1 through 50 inclusive |
| Payment method | Uppercase string from the documented enum | `paymentMethod: "TELEBIRR"`; allowed values are `CASH`, `TELEBIRR`, `CARD` |

Money is never sent or stored in the API contract as a decimal. Clients divide santim by 100 for display only. Any endpoint returning an amount must return the currency alongside it (currently `ETB`). All timestamps emitted by the API are UTC and end in `Z`.

### Create an order

`POST /api/v1/orders` accepts one menu item per order in this version. `totalAmountSantim` is the complete order amount in santim. `specialInstructions` is optional and may contain at most five strings. `order.schema.json` is the authoritative machine-readable definition.

Example:

```http
POST /api/v1/orders
Content-Type: application/json; charset=utf-8
```

```json
{
  "restaurantId": 1,
  "menuItemId": 1,
  "customerName": "Abebe Kebede",
  "deliveryAddress": "Bole, near Friendship Square, Addis Ababa",
  "customerPhone": "0912345678",
  "quantity": 2,
  "totalAmountSantim": 2415,
  "paymentMethod": "TELEBIRR",
  "specialInstructions": ["Please call on arrival"]
}
```

A successful create returns `201 Created`, the created order, and a `Location` header pointing to `GET /api/v1/orders/{id}`. The response includes `createdAtUtc` in UTC with a `Z` suffix.

### Validation error contract (HTTP 422)

A syntactically valid JSON request that fails field validation returns HTTP `422 Unprocessable Entity` with this envelope. Every field error includes a JSON Pointer (RFC 6901) identifying the failing property and a stable rule identifier, so a client can correct the request without guessing.

```json
{
  "code": "VALIDATION_FAILED",
  "message": "One or more fields failed validation. Correct the listed fields and submit the request again.",
  "fieldErrors": [
    {
      "pointer": "/quantity",
      "rule": "integer-range-1-to-50",
      "message": "Quantity must be between 1 and 50."
    }
  ]
}
```

`pointer` is a JSON Pointer to the property (for example `/customerPhone`). `rule` identifies the violated contract rule (for example `ethiopian-mobile-pattern`, `payment-method-enum`, `max-items-5`, or `integer-range-1-to-50`). `message` is a human-readable explanation. Multiple independent field failures are returned as separate entries in `fieldErrors`.

### Fixtures

- [`fixtures/valid-order.json`](../fixtures/valid-order.json) — valid create-order request.
- [`fixtures/invalid-order-quantity.json`](../fixtures/invalid-order-quantity.json) — fails only because quantity is below the minimum of 1.
- [`fixtures/invalid-order-phone.json`](../fixtures/invalid-order-phone.json) — fails only the Ethiopian mobile-number pattern.
- [`fixtures/invalid-order-extra-property.json`](../fixtures/invalid-order-extra-property.json) — fails only because `discountPercent` is not an allowed property.

### One menu item in three representations

The following examples describe the same menu item. JSON is the API's canonical representation; XML and CSV are illustrative interchange forms, not accepted by the create-order endpoint.

**JSON**

```json
{
  "id": 12,
  "name": "Doro Wat with Injera",
  "category": "Traditional",
  "priceSantim": 25000,
  "priceWithVATSantim": 28750,
  "currency": "ETB"
}
```

**XML**

```xml
<menuItem>
  <id>12</id>
  <name>Doro Wat with Injera</name>
  <category>Traditional</category>
  <priceSantim>25000</priceSantim>
  <priceWithVATSantim>28750</priceWithVATSantim>
  <currency>ETB</currency>
</menuItem>
```

**CSV row** (header shown for column order)

```csv
id,name,category,priceSantim,priceWithVATSantim,currency
12,"Doro Wat with Injera",Traditional,25000,28750,ETB
```

The three fixture files are also available as `fixtures/menu-item.json`, `fixtures/menu-item.xml`, and `fixtures/menu-item.csv`.

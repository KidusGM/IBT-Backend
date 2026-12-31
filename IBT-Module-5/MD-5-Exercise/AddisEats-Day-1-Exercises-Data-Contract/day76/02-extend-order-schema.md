# Exercise 2 — Extend the order schema

## Schema extension

The following JSON Schema fragment is intended to be merged into the existing order object's `properties`. `deliveryWindow` is optional; if supplied, both timestamps are mandatory. `instructions` is optional and limited to 140 characters.

```json
{
  "type": "object",
  "properties": {
    "deliveryWindow": {
      "type": "object",
      "properties": {
        "startsAt": { "type": "string", "format": "date-time", "pattern": "Z$" },
        "endsAt": { "type": "string", "format": "date-time", "pattern": "Z$" }
      },
      "required": ["startsAt", "endsAt"],
      "additionalProperties": false
    },
    "instructions": {
      "type": "string",
      "maxLength": 140
    }
  }
}
```

`format: date-time` checks an ISO-8601/RFC 3339 date-time when the validator enables format assertion; `pattern: Z$` additionally requires the UTC `Z` designator rather than a local offset. The existing root schema should retain its own `required` list and `additionalProperties` policy.

## Passing payload

```json
{
  "customerId": 42,
  "restaurantId": 7,
  "totalSantim": 125500,
  "placedAt": "2026-12-31T15:00:00Z",
  "status": "Pending",
  "deliveryWindow": {
    "startsAt": "2026-12-31T16:00:00Z",
    "endsAt": "2026-12-31T17:00:00Z"
  },
  "instructions": "Please call when you arrive."
}
```

## Failing payload

```json
{
  "customerId": 42,
  "restaurantId": 7,
  "totalSantim": 125500,
  "placedAt": "2026-12-31T15:00:00Z",
  "status": "Pending",
  "deliveryWindow": {
    "startsAt": "2026-12-31T16:00:00Z"
  },
  "instructions": "Please leave the order at the gate."
}
```

**Rejecting keyword:** `required` — the `deliveryWindow` object is present but omits `endsAt`.

**Assumption:** the supplied ZIP does not contain the Day 76 base `order.schema.json`; the field names above follow the exercise prompt and the Module 5 naming convention (`total_santim`, UTC timestamps). If the course's Part 2 schema uses different root property names, retain those names when merging this fragment.

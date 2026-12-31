# Exercise 5 — Translate a CBE payment advice

## Source limitation and working example

The supplied ZIP contains no CBE XML advice and no Part 3 handout. The XML below is therefore an **illustrative exercise fixture**, not a transcription of the missing course source. It includes the three values named in the prompt: a currency attribute, a value date, and an amount of `1255.00`.

```xml
<PaymentAdvice currency="ETB">
  <Reference>CBE-20261231-0098</Reference>
  <ValueDate>2026-12-31</ValueDate>
  <Amount>1255.00</Amount>
  <Payer>Sample Customer</Payer>
  <Payee>Addis Eats</Payee>
</PaymentAdvice>
```

## Canonical JSON shape

```json
{
  "provider": "CBE",
  "reference": "CBE-20261231-0098",
  "currencyCode": "ETB",
  "valueDate": "2026-12-31",
  "amountSantim": 125500,
  "payerName": "Sample Customer",
  "payeeName": "Addis Eats"
}
```

## Six canonical-form decisions

1. **Property names:** XML element names are mapped to consistent lower-camel-case JSON names.
2. **Currency:** the XML `currency` attribute is not discarded; it becomes the explicit JSON property `currencyCode`, normalized to uppercase ISO 4217 `ETB`.
3. **Value date:** a banking value date is a calendar date, not an instant; preserve it as ISO date `YYYY-MM-DD` and do not invent a time or timezone.
4. **Money representation:** `1255.00` ETB becomes integer minor units: `1255.00 × 100 = 125500` santim. This avoids binary floating-point rounding.
5. **Text values:** trim surrounding whitespace and preserve the reference and party names as strings; do not parse identifiers as numbers.
6. **Document structure:** XML attributes and elements are mapped into one explicit JSON object; no XML markup or attribute syntax leaks into the API contract.

**What happens to the three required values?** `currency="ETB"` becomes `currencyCode: "ETB"`; `ValueDate` becomes `valueDate: "2026-12-31"`; and `1255.00` becomes `amountSantim: 125500`.

**Important:** confirm these six labels and the original XML element names against the actual Part 3 lesson example when it is available. The supplied ZIP does not provide that source.

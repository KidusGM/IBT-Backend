# Day 17 — Four Validation Tests

`ComplaintClassificationValidator.Validate` is deliberately strict.

| Bad response | Expected result | Validation step |
|---|---|---|
| ``` ```json `{"category":"Delivery","confidence":0.9}` ``` ``` | Rejected | 1. JSON only |
| `Here is the answer: {"category":"Delivery","confidence":0.9}` | Rejected | 1. JSON only |
| `{"category":"FreeStuff","confidence":0.9}` | Rejected | 3. Allowed category |
| `{"category":"Payment","confidence":1.5}` | Rejected | 4. Confidence range |

The implementation also rejects non-object JSON, missing fields, wrong primitive types, and extra fields.

## Expected validation messages

1. Code fence: `Response is not JSON only.`
2. Prose preamble: `Response is not JSON only.`
3. Invented category: `Category is not allowed.`
4. Confidence 1.5: `Confidence must be between 0.0 and 1.0.`

These checks are deterministic and do not require a provider API call.

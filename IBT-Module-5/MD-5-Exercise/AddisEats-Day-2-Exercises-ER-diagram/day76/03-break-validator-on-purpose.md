# Exercise 3 — Break it on purpose

The expected results below are written before the run. These are test predictions, not claims that the validator was executed. The uploaded project contains no Part 2 JSON Schema validator or Day 76 test runner, so the cases are recorded against JSON syntax and the schema rules specified in the exercise.

| Case | Deliberately invalid payload | Expected error before validation | Actual rule / where prediction can be wrong |
|---|---|---|---|
| Trailing comma | `{"restaurantId":7,"totalSantim":125500,}` | JSON parser rejects malformed JSON near `}`. | Parser-level syntax error; JSON Schema never runs because parsing fails first. Exact message/position depends on parser. |
| Single quotes | `{'restaurantId':7,'totalSantim':125500}` | JSON parser rejects single-quoted property names/strings. | Parser-level syntax error; JSON requires double quotes. |
| Money as float | `{"restaurantId":7,"totalSantim":1255.00}` | Schema rejects `totalSantim` because it must be an integer in santim. | `type` (expected `integer`); a numeric JSON value with a decimal part is not an integer. Do not rely on a language's numeric coercion. |
| Out-of-range qty | `{"quantity":0}` | Schema rejects quantity below its minimum. | `minimum` if the Part 2 rule is `minimum: 1`. The prompt does not state the maximum; this example assumes quantity is at least 1. |
| Unexpected property | `{"restaurantId":7,"totalSantim":125500,"customerIsAdmin":true}` | Schema rejects an undeclared property. | `additionalProperties` when the containing object sets `additionalProperties: false`. |

## Fixtures

Each example is also saved under `fixtures/break-tests/`. The trailing-comma and single-quote examples are stored as `.txt`, not `.json`, because they are intentionally invalid JSON and should not be mistaken for valid JSON fixtures.

## Run record

- Validator executed: **No**.
- Reason: the uploaded archive does not include the Part 2 validator, schema file, or test harness; its `EXERCISES.md` is for Day 19 Postman.
- Therefore there is no honest actual-error transcript to compare with the predictions. Run these fixtures against the course validator when available and replace this note with its exact messages and JSON paths.

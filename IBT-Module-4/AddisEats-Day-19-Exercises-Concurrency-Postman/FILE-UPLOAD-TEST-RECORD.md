# Day 14 - File Upload Test Record

Record actual results from your local run. Expected outcomes are not evidence of a test.

## Exercise 2 - Owner restriction

Menu item ID tested: __________

Owner restaurant token result: __________

Different restaurant token result (expected `403 Forbidden`): __________

## Exercise 3 - Validation

| Test | Expected catalogue code | Actual HTTP status / response |
|---|---|---|
| No file | `UPLOAD_FILE_REQUIRED` | |
| Empty or over-5-MiB file | `UPLOAD_SIZE_INVALID` | |
| `.txt` extension | `UPLOAD_EXTENSION_NOT_ALLOWED` | |
| `.jpg` with `text/plain` | `UPLOAD_CONTENT_TYPE_MISMATCH` | |

## Exercise 4 - Signature validation

Text file renamed to `.jpg` (expected `UPLOAD_SIGNATURE_INVALID`): __________

Real JPEG upload (expected `201 Created`): __________

## Exercise 5 - Stream rewind

Result with rewind deliberately omitted; describe what the stored file looked like: __________

Result after restoring `input.Position = 0`: __________

## Exercise 6 - Generated name and Location

Response status: __________

Location header: __________

Original filename retained in response/metadata: __________

## Exercise 7 - Cache headers

Menu photo `Cache-Control` (expected `public, max-age=3600`): __________

Courier confirmation `Cache-Control` (expected `private, no-store`): __________

## Exercise 8 - Replacement cleanup

After first upload, files present: __________

After second upload, files present: __________

After third upload, files present (expected one current file): __________

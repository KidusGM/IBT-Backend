# AddisEats Day 14 Exercises - File Uploads

Eight exercises against the supplied AddisEats capstone. One commit per exercise.

1. Define `IFileStorage` and `LocalFileStorage`. Files are saved under the current user's LocalApplicationData directory, outside the project. Register storage as scoped and confirm upload folders are ignored by Git.
2. Add `POST /api/v1/menu-items/{id}/photo`, restricted to the owning restaurant, with a five-megabyte request-size limit and complete `ProducesResponseType` coverage.
3. Validate file size, extension against the allow-list (`.jpg`, `.jpeg`, `.png`, `.webp`) and declared content type. Each failure returns its own catalogue code.
4. Validate the actual file signature. Rename a text file to `.jpg`, upload it, and record the response. Then upload a real JPEG and record the successful response.
5. Deliberately remove `input.Position = 0` immediately before `_storage.SaveAsync`, upload a photograph, and open the saved file. Record what you observe. Restore the rewind and verify the saved image opens correctly. Do not commit the broken version.
6. The server generates a GUID filename and stores the original filename separately. A successful upload returns `201 Created` with a `Location` header pointing to the read endpoint.
7. Menu photo reads use `Cache-Control: public`. Courier confirmation upload/read endpoints use `Cache-Control: private, no-store`.
8. Upload three different photos for the same menu item. Each replacement deletes the previous file; verify that only the current file remains in the upload directory.

## Upload validation catalogue

| Code | Meaning |
|---|---|
| `UPLOAD_FILE_REQUIRED` | No file was supplied |
| `UPLOAD_SIZE_INVALID` | File is empty or exceeds 5 MiB |
| `UPLOAD_EXTENSION_NOT_ALLOWED` | Extension is not on the allow-list |
| `UPLOAD_CONTENT_TYPE_MISMATCH` | Declared content type does not match the extension |
| `UPLOAD_SIGNATURE_INVALID` | File bytes do not match the declared image type |
| `MENU_ITEM_NOT_FOUND` | Menu item does not exist |
| `MENU_PHOTO_NOT_FOUND` | Menu item has no readable photo |
| `ORDER_NOT_FOUND` | Order does not exist |
| `COURIER_CONFIRMATION_NOT_FOUND` | No confirmation file is available |

## Endpoints

- `POST /api/v1/menu-items/{id}/photo` - restaurant owner uploads/replaces a menu photo (`multipart/form-data`, field name `file`).
- `GET /api/v1/menu-items/{id}/photo` - public menu photo read.
- `POST /api/v1/orders/{orderId}/courier-confirmation` - courier uploads/replaces an order confirmation (`multipart/form-data`, field name `file`).
- `GET /api/v1/orders/{orderId}/courier-confirmation` - authenticated courier reads the confirmation.

The in-memory capstone stores upload metadata on the in-memory menu item/order objects. Restarting the API clears that metadata, while files remain on disk; persistent metadata requires a database in a later exercise.

## Test record

Record actual local responses and observations in `FILE-UPLOAD-TEST-RECORD.md`. Do not mark a test as passed until it has been run locally.

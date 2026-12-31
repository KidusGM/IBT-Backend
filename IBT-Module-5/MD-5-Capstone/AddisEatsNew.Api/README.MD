## API Standard

See [docs/schema-design.md](docs/schema-design.md) for the PostgreSQL relational design, 3NF relations, delete rules, CHECK constraints, and crow's-foot ER diagram.

See [docs/api-standard.md](docs/api-standard.md) for canonical data formats, the create-order JSON Schema, validation errors, and request fixtures.

## API Route Table

| Method | Endpoint | Description | Success | Failure |
|---|---|---|---|---|
| GET | `/api/v1/menu-items` | Retrieve menu items | 200 | 500 |
| GET | `/api/v1/menu-items/{id}` | Retrieve menu item by ID | 200 | 400, 404, 500 |
| GET | `/api/v1/orders/{id}` | Retrieve order by ID | 200 | 400, 404, 500 |
| POST | `/api/v1/orders` | Create an order | 201 | 422, 404, 409, 500 |
| GET | `/api/v1/restaurants` | Retrieve restaurants | 200 | 500 |
| GET | `/api/v1/restaurants/{id}` | Retrieve restaurant by ID | 200 | 400, 404, 500 |
| GET | `/api/v1/restaurants?name={name}` | Filter restaurants by name | 200 | 400, 500 |
| GET | `/api/v1/restaurants?is-active=true` | Retrieve active restaurants | 200 | 400, 500 |

## Error Catalog

| Status Code | Error | Description |
|---|---|---|
| 400 | Bad Request | Malformed request syntax |
| 422 | Unprocessable Entity | Request fields fail the API data contract |
| 404 | Not Found | The requested resource does not exist |
| 409 | Conflict | The request conflicts with existing data |
| 500 | Internal Server Error | An unexpected server error occurred |

## Error Response Format

Field validation failures on `POST /api/v1/orders` use the documented HTTP 422 envelope in [docs/api-standard.md](docs/api-standard.md). Other application errors use the ASP.NET Problem Details shape; for example:

```json
{
  "status": 404,
  "title": "Resource not found",
  "detail": "The requested resource was not found."
}
```

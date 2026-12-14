# AddisEats Day 19 — Postman

Eight exercises against the capstone. Exercise 7 is the one that matters — a suite that only passes the first time is testing your database. One commit each.

1. **OpenAPI import**: Import `docs/openapi.json` and organise the result into numbered folders matching your controllers. Record anything the import could not generate.
2. **Local environment**: Create a local environment with `baseUrl` and credentials, with the password read from a process environment variable rather than stored.
3. **Setup folder**: Write a setup folder that registers a unique customer using a pre-request script and captures the access token into the environment.
4. **Regression scenarios**: Write the twelve scenarios from the regression suite table, naming each request after its outcome rather than its URL.
5. **Strict schema test**: Add a schema test with `additionalProperties: false` to your two list endpoints. Then deliberately return the entity instead of the DTO and confirm the test fails.
6. **Cross-account test**: Add the cross-account test: log in as a second customer and read the first one's order. Assert `403` specifically, not merely "not 200".
7. **Repeatable Newman run**: Run the whole suite with Newman twice in a row without touching the database. If the second run fails, fix the suite rather than the database.
8. **HTML report**: Export an HTML report, commit it under `docs/`, and add a line to your README saying how to run the suite.

## Commit discipline

Make one commit for each exercise. Record import limitations, test assertions, repeat-run results, and the report location before committing.

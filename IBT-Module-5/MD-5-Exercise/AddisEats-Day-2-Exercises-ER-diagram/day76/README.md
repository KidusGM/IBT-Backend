# Day 76 — Addis Eats Data Contract Exercises

This folder contains the six completed exercises in the requested order. The main write-up is [`AddisEats-Day-1-Exercises-Data-Contract.md`](../AddisEats-Day-1-Exercises-Data-Contract.md).

## Contents
1. [`01-data-classification.md`](01-data-classification.md)
2. [`02-extend-order-schema.md`](02-extend-order-schema.md)
3. [`03-break-validator-on-purpose.md`](03-break-validator-on-purpose.md)
4. [`04-repair-csv-rows.md`](04-repair-csv-rows.md)
5. [`05-cbe-payment-advice.md`](05-cbe-payment-advice.md)
6. [`06-conversion-trace.md`](06-conversion-trace.md)

## Fixtures
- [`fixtures/order-valid.json`](fixtures/order-valid.json)
- [`fixtures/order-invalid-instructions-too-long.json`](fixtures/order-invalid-instructions-too-long.json)
- [`fixtures/break-tests/`](fixtures/break-tests/) contains the five deliberately invalid examples.
- [`fixtures/cbe-payment-advice.xml`](fixtures/cbe-payment-advice.xml) is a clearly labelled illustrative XML input because the referenced Part 3 XML was not present in the supplied archive.

## Source limitations
The supplied archive includes an Addis Eats ASP.NET API project and its own README, but its `EXERCISES.md` describes a Day 19 Postman exercise. It does not include the Part 1–4 lesson handouts, the actual Part 3 CBE XML, or a Module 4 API project. Where those missing sources affect exact wording or examples, this submission labels assumptions instead of presenting them as source facts. Exercise 6 traces the available `POST /api/v1/orders` endpoint in the supplied project as the closest available concrete example.

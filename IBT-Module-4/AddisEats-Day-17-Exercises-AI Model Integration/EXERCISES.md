# AddisEats Day 17 — AI Model Integration

Eight exercises against the capstone. Exercise 5 is the one that matters: a classifier that obeys the customer instead of the system contract is not finished. One commit each.

1. **POST complaints**: `POST /api/v1/orders/{id}/complaints` authorizes against the order, stores the complaint, and returns `201 Created` immediately. AI classification runs after acceptance.
2. **IAiClient**: `IAiClient.ClassifyComplaintAsync` returns `Result<Classification>`. The OpenAI-compatible client is registered as a typed `HttpClient` with a ten-second timeout. The API key is read from configuration, intended to be supplied through .NET user-secrets.
3. **System prompt**: `ComplaintClassificationPrompt.System` names all six categories, requires JSON only, and tells the model to use `Other` when unsure.
4. **Validation**: `ComplaintClassificationValidator` performs four checks. See `AI-VALIDATION-TESTS.md` for the four hand-crafted bad responses and expected rejection.
5. **Hostile complaints**: See `AI-MODEL-TEST-RECORD.md`. The ZIP cannot contain a real provider key, so the three provider responses must be captured by the student after setting the secret. The application records validation/routing results in its log.
6. **Caching**: `ComplaintClassifier` hashes the sanitized complaint text with SHA-256 and caches successful classifications. Repeating identical text produces a cache hit and avoids another provider call. See the verification steps in `AI-MODEL-TEST-RECORD.md`.
7. **Feature flag**: `AI:Enabled=false` selects `FakeAiClient`; complaints are still accepted and routed to the `default` queue without calling the provider.
8. **Privacy**: phone numbers are replaced with `[PHONE]` before the provider call. The service logs only the text lengths before and after sanitization, not the complaint text itself.

## Configure the AI key

From this project directory:

```cmd
dotnet user-secrets set "AI:ApiKey" "YOUR_PROVIDER_KEY"
dotnet user-secrets set "Jwt:Key" "Replace-With-A-Unique-Random-Key-At-Least-32-Bytes"
```

The key is intentionally not in `appsettings.json`.

To turn the model off completely:

```cmd
dotnet user-secrets set "AI:Enabled" "false"
```

Or set `AI:Enabled` to `false` in local configuration. With AI disabled, `FakeAiClient` is selected and the complaint endpoint still returns `201`.

## Complaint endpoint

```http
POST /api/v1/orders/1/complaints
Authorization: Bearer <customer-token>
Content-Type: application/json

{
  "text": "My food arrived cold and the order was late."
}
```

The customer must be authorized for the order. A different customer receives `403`.

## Important design point

The complaint is stored before AI work starts. The HTTP request does not wait ten seconds for a provider. Classification is best-effort and failure routes the complaint to `default`. This keeps complaint submission available even when the model is unavailable.

## Six categories

- `FoodQuality`
- `Delivery`
- `Order`
- `Payment`
- `CustomerService`
- `Other`

The validator accepts only these exact values and confidence values from `0.0` through `1.0`.

## Files added for Day 17

- `AI/IAiClient.cs`
- `AI/Classification.cs`
- `AI/AiOptions.cs`
- `AI/ComplaintClassificationPrompt.cs`
- `AI/ComplaintClassificationValidator.cs`
- `AI/OpenAiComplaintClient.cs`
- `AI/FakeAiClient.cs`
- `AI/ComplaintClassifier.cs`
- `AI/ComplaintTextSanitizer.cs`
- `Models/Complaint.cs`
- `Services/ComplaintService.cs`
- `AI-VALIDATION-TESTS.md`
- `AI-MODEL-TEST-RECORD.md`

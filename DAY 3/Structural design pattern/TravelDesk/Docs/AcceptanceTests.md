# Acceptance tests and diagnostic evidence

The executable test runner is Tests/AcceptanceTests.cs. Run:

```powershell
dotnet run -- --test | Tee-Object -FilePath Docs/actual-test-results.txt
```

**Execution status:** Not executed in the authoring environment because the .NET SDK is unavailable. The following is the expected outcome and the tests are implemented to verify it. Capture actual output on a machine with .NET 10 before submitting.

| Test | Assertion |
|---|---|
| A01 | Internal booking succeeds; reference, INR 4500.50 and history are present. |
| A02 | Legacy booking succeeds; customer, property, arrival 20270115, departure 20270117, STD and 450050 paise match. |
| A03 | Deluxe maps to DLX, date to 20270116 and charge to 600025 paise; normalized INR 6000.25. |
| A04 | H102 fails with unavailable message, zero amount and no history. |
| A05 | H999 fails with invalid-provider-request message; invalid room class rejected by supplier when called directly. |
| A06 | Invalid nights, date, and checkout overflow rejected before either provider is called. |
| A07 | Invalid room, amount, precision and blank identifiers rejected before either provider is called. |
| A08 | End-of-month checkout is 20270202. |
| A09 | Both providers are used through one BookingService and return the same normalized response type. |
| A10 | Successes before/after failed operations are preserved; failed operations never appear in history. |

## Expected diagnostic lines

These are sample expected lines, not a recorded execution:

```text
A02 diagnostic: customer=EMP1001, property=H101, arrival=20270115, departure=20270117, room=STD, charge=450050 paise
A03 diagnostic: customer=EMP1001, property=H101, arrival=20270115, departure=20270116, room=DLX, charge=600025 paise
A08 diagnostic: customer=EMP1001, property=H101, arrival=20270131, departure=20270202, room=STD, charge=450050 paise
```

The diagnostics are generated from the internal LastRequest value captured by LegacyHotelProvider when Reserve receives its request. They are not reconstructed from the original application input. The public legacy contract is not extended for diagnostics.

For A06 and A07, the real legacy provider's internal CallCount and a test double's CallCount verify that neither receives an invalid request.

When successful, the runner ends with `10/10 acceptance tests passed.` Any failed assertion reports FAIL with a message and produces exit code 1.

## Manual console verification

1. Choose option 1, enter the example request from README.md; expect a success.
2. Choose option 2 with the same input; expect a success and legacy reservation reference.
3. Choose option 2 again with H102; expect failure.
4. Choose option 3; expect exactly two successful entries, one Internal and one Legacy.
5. Choose option 4 to exit.

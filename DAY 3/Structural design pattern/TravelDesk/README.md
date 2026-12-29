# TravelDesk — Adapter Design Pattern

A local C# .NET 10 console application integrating a simulated legacy hotel provider through the existing TravelDesk booking contract. No database, external services, credentials or real payments.

## Run

Install the .NET 10 SDK, extract the ZIP, and open the TravelDesk folder.

```powershell
dotnet build
dotnet run
```

Use menu options 1–4. Example input:

| Field | Value |
|---|---|
| Employee ID | EMP1001 |
| Hotel code | H101 |
| Check-in date | 2027-01-15 |
| Nights | 2 |
| Room type | Standard |
| Total amount | 4500.50 |

Run executable acceptance checks:

```powershell
dotnet run -- --test
```

Capture real evidence (PowerShell):

```powershell
dotnet run -- --test | Tee-Object -FilePath Docs/actual-test-results.txt
```

The self-test mode uses no external test framework or NuGet packages. It prints PASS/FAIL and actual supplier diagnostics for A02, A03 and A08. Exit code 0 means all tests passed, 1 means at least one failed. The SDK was not available in the authoring environment, so build and execution must be verified on your machine.

## Project structure

```text
TravelDesk/
  TravelDesk.csproj
  Program.cs
  Models/
    BookingInput.cs
    BookingRequest.cs
    BookingResponse.cs
    BookingHistoryEntry.cs
  Providers/
    IBookingProvider.cs
    InternalHotelProvider.cs
    LegacyHotelAdapter.cs
  Legacy/
    LegacyRequest.cs
    LegacyResponse.cs
    LegacyHotelProvider.cs
  Services/
    BookingValidator.cs
    BookingService.cs
    BookingConsole.cs
  Tests/
    AcceptanceTests.cs
  Docs/
    Design.md
    AcceptanceTests.md
```

## Design choices

- The application contract uses DateOnly, int nights, decimal INR, and a canonical room name. Raw console input is validated before reaching providers.
- Employee ID and hotel code must be nonempty. No specific ID pattern is mandated. Hotel codes are normalized to uppercase and room names are matched case-insensitively.
- H101/H102 availability rules apply specifically to the legacy supplier. The internal simulation accepts all application-valid requests because internal availability rules were not specified.
- Failed responses carry no reference and zero charged amount; only successful bookings enter history.
- The simulation's public LegacyRequest, LegacyResponse and Reserve method use only legacy data formats. Internal diagnostics record the exact received request without changing this public contract.
- All bookings are stored in memory and disappear when the application closes.

## Pattern roles

- Target: IBookingProvider
- Adaptee: LegacyHotelProvider
- Adapter: LegacyHotelAdapter
- Client: BookingService
- Existing compatible implementation: InternalHotelProvider

See Docs/Design.md for the diagram, workflow, conversion examples and review answers. See Docs/AcceptanceTests.md for the test cases and expected diagnostic evidence.

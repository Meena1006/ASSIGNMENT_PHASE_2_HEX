# MovieMax – Cinema Booking and Showtime Management System

## Requirements
- .NET 10 SDK
- Local MongoDB Community Server running at mongodb://localhost:27017
- mongosh (or use the Compass shell)
- Internet access when NuGet restores packages

## Setup (PowerShell)
1. Extract this project and open a terminal in the MovieMaxConsoleApp folder.
2. Start the MongoDB Windows service if it is not running (administrator terminal): `Start-Service MongoDB`.
3. Seed the empty collection once: `mongosh "mongodb://localhost:27017" --file seed.js`.
4. Restore and build: `dotnet restore`, then `dotnet build`.
5. Run: `dotnet run`.

The seed script creates the collection through index creation, adds six documents, and enforces unique showId values. Do not rerun it on a seeded collection: the unique index will reject duplicates.
Prices use BSON Decimal128 and C# decimal.

## Verify expected operations against initial data
- Search Tamil: S102 and S104.
- Price range 150–250: S101, S102, S104 and S105.
- Available shows: S101, S102, S103 and S105.
- Book 3 tickets for S101: 65 -> 62, Rs. 750.
- Cancel 2 tickets for S101 after booking: 62 -> 64.
- Booking S104 and S106 fails.
- Invalid input is rejected; booking/cancellation uses conditional atomic updates.

These are expected checks, not results from a live MongoDB execution. This environment did not have .NET or MongoDB installed.

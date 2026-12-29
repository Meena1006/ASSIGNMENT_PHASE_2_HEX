# Design and review

## Structural pattern diagram

```text
                     BookingConsole
                           |
                           v
                     BookingService
                     (shared client)
                           |
                           v
                    IBookingProvider
                     (target)
                    /              \
                   / implements     \ implements
                  v                  v
         InternalHotelProvider    LegacyHotelAdapter
                                       |
                                       | wraps/delegates
                                       v
                                 LegacyHotelProvider
                                    (adaptee)

  BookingService --> BookingValidator --> BookingRequest
  BookingService --> BookingHistoryEntry (success only)
```

## Workflow

1. Program creates the internal provider and wraps the simulated legacy provider in an adapter.
2. BookingConsole selects a provider at the menu and reads input using one common method.
3. BookingService asks BookingValidator to parse and validate the raw input.
4. When invalid, BookingService returns a normalized failure before calling any provider.
5. When valid, BookingService invokes IBookingProvider.Book.
6. InternalHotelProvider accepts the normalized request directly. LegacyHotelAdapter translates the normalized fields, delegates to Reserve, and converts the legacy response back to BookingResponse.
7. BookingService records only successes. BookingConsole displays the same response fields for both providers.

## Conversion example

| Application | Legacy |
|---|---|
| EMP1001 | CustomerReference = EMP1001 |
| H101 | PropertyReference = H101 |
| 2027-01-15 | ArrivalDate = 20270115 |
| 2 nights | DepartureDate = 20270117 |
| Standard | RoomClass = STD |
| INR 4500.50 | Charge = 450050 |
| Success | ResultCode = 0 |
| Reference | ConfirmationNumber |
| INR 4500.50 | ChargedAmount / 100m |

DateOnly.AddDays calculates valid calendar rollover. The invariant culture fixes date parsing/formatting. Decimal values validated to a maximum of two written fractional digits multiply by 100m exactly. The largest acceptable charge is 10,000,000 paise, safely within int range.

Result 1 maps to an unavailable failure; result 2 maps to an invalid-provider-request failure. The booking service never needs these codes or supplier-specific formats.

## Review questions

**1. Why was direct integration difficult?**

The new supplier requires different parameter formats and produces a different response. Direct integration would introduce extra branches, conversions and supplier dependencies into the common workflow, making maintenance and testing more difficult.

**2. How is the legacy interface incompatible?**

TravelDesk expects dates as DateOnly values, nights as an integer, descriptive room names and a decimal INR amount. The legacy supplier wants compact arrival/departure date strings, room codes and integer paise. The legacy response uses a numeric result code rather than a Boolean status and human-readable message.

**3. Where are conversions placed and why?**

All conversions are in LegacyHotelAdapter. It implements IBookingProvider, wraps LegacyHotelProvider, translates the app request before calling Reserve and converts the response back afterward. The client and supplier remain independent of each other's types.

**4. How could another incompatible provider be integrated?**

Create another class implementing IBookingProvider, wrap that provider and perform its required conversions inside the new adapter. Register or select the adapter in the composition layer. BookingService, its validation, its successful-history logic and the response-display method do not change.

**Why structural?**

Adapter is structural because it changes how two existing, incompatible components fit together through object composition. It is not a creational pattern that controls object creation, nor a behavioral pattern whose primary purpose is coordinating behaviors between objects. This implementation uses object composition, with the adapter holding a reference to the adaptee.


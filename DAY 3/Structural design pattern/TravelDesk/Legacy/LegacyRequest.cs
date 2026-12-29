namespace TravelDesk.Legacy;

// Fixed external request contract: keep the public shape unchanged.
public sealed record LegacyRequest(
    string CustomerReference,
    string PropertyReference,
    string ArrivalDate,
    string DepartureDate,
    string RoomClass,
    int Charge);

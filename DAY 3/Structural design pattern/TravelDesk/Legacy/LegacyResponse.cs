namespace TravelDesk.Legacy;

// Fixed external response contract.
public sealed record LegacyResponse(
    int ResultCode,
    string? ConfirmationNumber,
    int ChargedAmount);

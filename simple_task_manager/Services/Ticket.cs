namespace TicketManager.Services;

public record Ticket(
    int Id,
    string Name,
    Status Status
);

public record TicketRow(
    long Id,
    string Name,
    string Status
);
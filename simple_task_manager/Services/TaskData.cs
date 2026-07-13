namespace TaskManager.Services;

public record TaskData(
    int Id,
    string Name,
    Status Status
);

public record TaskRow(
    long Id,
    string Name,
    string Status
);
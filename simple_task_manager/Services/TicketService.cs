using Data.Connection;
using Dapper;
using Npgsql;

namespace TicketManager.Services;

class TicketService: ITicketService
{
    private readonly NpgsqlConnection _connection = Connection.GetConnection();

    public Ticket CreateTicket(Ticket ticket)
    {
        var sql = """
        INSERT INTO task (name, status)
        VALUES (@Name, @TaskStatus)
        RETURNING *
        """;
        var args = new { Name=ticket.Name, TaskStatus=MapStatus(ticket.Status) };
        var createdTicket = _connection.QuerySingle<TicketRow>(sql, args);
        return MapSingleTicketRowToTicket(createdTicket);
    }

    public List<Ticket> GetTickets()
    {
        var sql = "SELECT * FROM task";
        var result = _connection.Query<TicketRow>(sql).ToList();
        return result.Select(item => new Ticket((int)item.Id, item.Name, ParseStatus(item.Status))).ToList();
    }

    public Ticket UpdateTicket(int id, Ticket ticket)
    {
        var sql = """
        UPDATE task
        SET
            name = @Name,
            status = @Status
        WHERE
            id = @Id
        RETURNING *;
        """;
        var result = _connection.QuerySingle<TicketRow>(sql, ticket);
        return MapSingleTicketRowToTicket(result);
    }

    private static string MapStatus(Status status) => status switch
    {
        Status.IN_PROGRESS => "IN_PROGRESS",
        Status.DONE => "DONE",
        Status.TODO => "TODO",
        //_ => throw new Exception($"Unknown enum status {status}")
        _ => "TODO"
    };

    private static Status ParseStatus(string status) => status switch
    {
        "IN_PROGRESS" => Status.IN_PROGRESS,
        "DONE" => Status.DONE,
        "TODO" => Status.TODO,
        //_ => throw new Exception($"Unknown string status: {status}")
        _ => Status.TODO
    };

    private static Ticket MapSingleTicketRowToTicket(TicketRow ticketRow)
    {
        Status newStatus = ParseStatus(ticketRow.Status);
        return new Ticket(
            (int)ticketRow.Id,
            ticketRow.Name,
            newStatus
        );
    }
    
}
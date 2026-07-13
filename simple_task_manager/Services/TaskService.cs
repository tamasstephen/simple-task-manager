using Data.Connection;
using Dapper;
using Npgsql;

namespace TaskManager.Services;

class TaskService: ITaskService
{
    private readonly NpgsqlConnection _connection = Connection.GetConnection();

    public TaskData CreateTask(TaskData task)
    {
        var sql = """
        INSERT INTO task (name, status)
        VALUES (@Name, @TaskStatus)
        RETURNING *
        """;
        var args = new { Name=task.Name, TaskStatus=MapStatus(task.Status) };
        var createdTask = _connection.QuerySingle<TaskRow>(sql, args);
        Status newStatus = ParseStatus(createdTask.Status);
        return new TaskData(
            (int)createdTask.Id,
            createdTask.Name,
            newStatus
        );

    }

    public List<TaskData> GetTasks()
    {
        var sql = "SELECT * FROM task";
        var result = _connection.Query<TaskRow>(sql).ToList();
        return result.Select(item => new TaskData((int)item.Id, item.Name, ParseStatus(item.Status))).ToList();
    }

    private static string MapStatus(Status status) => status switch
    {
        Status.IN_PROGRESS => "IN_PROGRESS",
        Status.DONE => "DONE",
        Status.TODO => "TODO",
        //_ => throw new Exception($"Unknown enum status {status}")
        _ => "TODO"
    };

    private Status ParseStatus(string status) => status switch
    {
        "IN_PROGRESS" => Status.IN_PROGRESS,
        "DONE" => Status.DONE,
        "TODO" => Status.TODO,
        //_ => throw new Exception($"Unknown string status: {status}")
        _ => Status.TODO
    };
    
}
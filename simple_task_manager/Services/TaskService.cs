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
        VALUES ('@name', '@status')
        RETURNING *
        """;
        object parameters =  new {name=task.Name, status=task.TaskStatus} ;
        var createdTask = _connection.QuerySingle<TaskData>(sql, parameters);

        return createdTask;
    }

    public List<TaskData> GetTasks()
    {
        var sql = "SELECT * FROM task";
        var result = _connection.Query<TaskData>(sql).ToList();
        return result;
    }
}
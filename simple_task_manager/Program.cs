using TaskManager.Services;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

app.MapGet("/", (ITaskService service) =>
{
    var tasks = service.GetTasks();
    return TypedResults.Ok(tasks);
});

app.MapPost("/task", (ITaskService service, TaskData task) =>
{
    var createdTask = service.CreateTask(task);
    return TypedResults.Ok(createdTask);
});

app.Run();

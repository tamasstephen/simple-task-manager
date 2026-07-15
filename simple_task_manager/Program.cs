using TicketManager.Services;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<TicketExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<ITicketService, TicketService>();

var app = builder.Build();
app.UseExceptionHandler();

app.MapGet("/", (ITicketService service) =>
{
    var tasks = service.GetTickets();
    return TypedResults.Ok(tasks);
});

app.MapPost("/ticket", (ITicketService service, Ticket task) =>
{
    var createdTask = service.CreateTicket(task);
    return TypedResults.Ok(createdTask);
});

app.MapPatch("/ticket/{id}", (int id, ITicketService service, Ticket ticket) =>
{
    var result = service.UpdateTicket(id, ticket);
    return TypedResults.Ok(result);

});

app.MapDelete("/ticket/{id}", (int id, ITicketService service) =>
{
    service.DeleteTicket(id);
    return TypedResults.NoContent();
});

app.Run();

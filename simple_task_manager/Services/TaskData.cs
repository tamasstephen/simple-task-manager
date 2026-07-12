namespace TaskManager.Services;

class TaskData()
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public Status TaskStatus {get; set;}
}
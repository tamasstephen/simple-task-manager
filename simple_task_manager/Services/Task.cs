namespace TaksManager.Services;

class Task()
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public Status TaskStatus {get; set;}
}
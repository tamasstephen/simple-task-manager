namespace TaskManager.Services;

interface ITaskService
{
    public TaskData CreateTask(TaskData task);
    
    public List<TaskData> GetTasks();
}
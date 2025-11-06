namespace TasksManagement.Domain.Models;

public class ManagedTask
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public ManagedTaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime CompletedAt { get; set; }
}

namespace TasksManagement.Domain.Models;

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum ManagedTaskStatus
{
    Pending,
    InProgress,
    Completed,
    Canceled
}

public enum ErrorCode
{
    Success,
    NotFound,
    BadRequest,
    ServerError,
    Conflict,
    Created
}

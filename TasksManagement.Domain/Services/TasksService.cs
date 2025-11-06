using TasksManagement.Domain.Interfaces;
using TasksManagement.Domain.Models;

namespace TasksManagement.Domain.Services;

public class TasksService(ITaskRepository taskRepository) : ITasksService
{
    private ITaskRepository _taskRepository = taskRepository;

    public Task<Result<ManagedTask>> Create(ManagedTask task)
    {
       var validationResult = ValidateTask(task);
       if (validationResult.ErrorCode != ErrorCode.Success)
            return Task.FromResult(Result<ManagedTask>.Failure(validationResult.ErrorDescription, validationResult.ErrorCode));
        return  _taskRepository.Create(task);        
    }

    public Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus status)
    {
        return  _taskRepository.Get(status);
    }

    public Task<Result<ManagedTask>> GetById(int id)
    {
       return _taskRepository.GetById(id);
    }

    private Result<bool> ValidateTask(ManagedTask task)
    {
        if (task == null)
            return Result<bool>.Failure("Task cannot be null.", ErrorCode.BadRequest);

        if (string.IsNullOrWhiteSpace(task.Title))
            return Result<bool>.Failure("Task title is required.", ErrorCode.BadRequest);

        if (task.CompletedAt != default(DateTime) && task.CompletedAt < DateTime.UtcNow)
            return Result<bool>.Failure("Due date cannot be in the past.", ErrorCode.BadRequest);
            
         return Result<bool>.Success(true);    
    }
}

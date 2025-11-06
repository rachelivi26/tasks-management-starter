using System.Collections.Concurrent;
using TasksManagement.Domain.Interfaces;
using TasksManagement.Domain.Models;

namespace TasksManagement.Data;

public class TaskRepository : ITaskRepository
{
    ConcurrentDictionary<int, ManagedTask>  _tasks= new ConcurrentDictionary<int, ManagedTask>();
    private static int _currentId = 0;
    public Task<Result<ManagedTask>> Create(ManagedTask task)
    {
        if (TaskTitleExists(task.Title))
        {
            return Task.FromResult(new Result<ManagedTask>
            {
                ErrorCode = ErrorCode.Conflict,
                ErrorDescription = $"A task with the title '{task.Title}' already exists."
            });
        }
        int newId = Interlocked.Increment(ref _currentId);
        task.Id = newId;
        task.CreateAt = DateTime.UtcNow;

        _tasks[newId] = task;

        return Task.FromResult(new Result<ManagedTask>
        {
            ErrorCode = ErrorCode.Created,
            ErrorDescription = "Task created successfully.",
            Data = task
        }); ;
    }

    public Task<Result<List<ManagedTask>>> Get(ManagedTaskStatus? status)
    {
        IEnumerable<ManagedTask> allTasks = _tasks.Values;
        if (status.HasValue)
        {
            allTasks = allTasks.Where(t => t.Status == status.Value);
        }
        var taskList = allTasks.OrderBy(t => t.CreateAt)?.ToList();
       return Task.FromResult(Result<List<ManagedTask>>.Success(taskList));
    }

    public Task<Result<ManagedTask>> GetById(int id)
    {
        if (_tasks.TryGetValue(id, out var task))
        {
            return Task.FromResult(Result<ManagedTask>.Success(task));
        }
        return Task.FromResult(Result<ManagedTask>.Failure($"Task {id} not found.", ErrorCode.NotFound));
    }

    private bool TaskTitleExists(string title)
    {
        return _tasks.Values.Any(t =>
            string.Equals(t.Title, title, StringComparison.OrdinalIgnoreCase));
    }
}

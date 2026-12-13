using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Tasks;

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> GetByProjectAsync(int projectId, TaskItemStatus? status, int? assigneeId, CancellationToken ct);
    Task<TaskDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<TaskDto> CreateAsync(int projectId, int userId, CreateTaskRequest request, CancellationToken ct);
    Task<TaskDto?> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken ct);
    Task<TaskDto?> AssignAsync(int id, AssignTaskRequest request, CancellationToken ct);
    Task<TaskDto?> ChangeStatusAsync(int id, ChangeTaskStatusRequest request, CancellationToken ct);
}
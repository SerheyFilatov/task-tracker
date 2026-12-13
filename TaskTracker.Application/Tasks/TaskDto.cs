using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Tasks;

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    int ProjectId,
    int CreatedByUserId,
    int? AssigneeId,
    DateTime? Deadline,
    TaskItemStatus Status,
    DateTime CreatedAt);
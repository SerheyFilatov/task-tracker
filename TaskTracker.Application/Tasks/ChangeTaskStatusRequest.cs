using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Tasks;

public record ChangeTaskStatusRequest(TaskItemStatus Status);
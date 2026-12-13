namespace TaskTracker.Application.Projects;

public record ProjectDto(int Id, string Name, string? Description, int CreatedByUserId, DateTime CreatedAt);
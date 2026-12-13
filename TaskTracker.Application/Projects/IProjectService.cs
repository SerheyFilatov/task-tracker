namespace TaskTracker.Application.Projects;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetAllAsync(CancellationToken ct);
    Task<ProjectDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
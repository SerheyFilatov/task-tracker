namespace TaskTracker.Application.ProjectMembers;

public interface IProjectMemberService
{
    Task<IReadOnlyList<ProjectMemberDto>> GetByProjectAsync(int projectId, CancellationToken ct);
    Task<ProjectMemberDto> AddAsync(int projectId, AddProjectMemberRequest request, CancellationToken ct);
    Task RemoveAsync(int projectId, int userId, CancellationToken ct);
}
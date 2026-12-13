namespace TaskTracker.Application.Comments;

public interface ICommentService
{
    Task<IReadOnlyList<CommentDto>> GetByTaskAsync(int taskItemId, CancellationToken ct);
    Task<CommentDto> CreateAsync(int taskItemId, int userId, CreateCommentRequest request, CancellationToken ct);
    Task DeleteAsync(int commentId, CancellationToken ct);
}
namespace TaskTracker.Application.Attachments;

public interface IAttachmentService
{
    Task<IReadOnlyList<AttachmentDto>> GetByTaskAsync(int taskItemId, CancellationToken ct);
    Task<AttachmentDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<AttachmentDto> CreateAsync(int taskItemId, int userId, CreateAttachmentRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
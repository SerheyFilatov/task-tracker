namespace TaskTracker.Application.Attachments;

public record AttachmentDto(int Id, int TaskItemId, string FileName, string ContentType, long SizeBytes, int CreatedByUserId, DateTime CreatedAt);
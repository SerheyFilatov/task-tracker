namespace TaskTracker.Application.Attachments;

public record CreateAttachmentRequest(string FileName, string ContentType, long SizeBytes);
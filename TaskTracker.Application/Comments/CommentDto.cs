namespace TaskTracker.Application.Comments;

public record CommentDto(int Id, int TaskItemId, string Text, int CreatedByUserId, DateTime CreatedAt);
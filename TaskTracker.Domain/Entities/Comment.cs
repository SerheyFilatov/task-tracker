namespace TaskTracker.Domain.Entities;

public class Comment
{
    public int Id { get; set; }
    public int TaskItemId { get; set; }
    public string Text { get; set; } = string.Empty;
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
namespace MeetMind.Application.DTOs.Meetings;

public class ActionItemDto
{
    public int Id { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string TaskDescription { get; set; } = string.Empty;
    public string? DueText { get; set; }
}
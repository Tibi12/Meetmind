namespace MeetMind.Application.DTOs.Meetings;

public class AiMeetingAnalysisDto
{
    public string Summary { get; set; } = string.Empty;
    public List<AiActionItemDto> ActionItems { get; set; } = new();
    public List<string> Decisions { get; set; } = new();
}

public class AiActionItemDto
{
    public string Owner { get; set; } = string.Empty;
    public string Task { get; set; } = string.Empty;
    public string? Deadline { get; set; }
}
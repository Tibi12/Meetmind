namespace MeetMind.Application.DTOs.Meetings;

public class MeetingDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string RawTranscript { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public List<TranscriptEntryDto> TranscriptEntries { get; set; } = new();
    public List<ActionItemDto> ActionItems { get; set; } = new();
    public List<DecisionItemDto> Decisions { get; set; } = new();
    public string SummaryText { get; set; } = string.Empty;
}
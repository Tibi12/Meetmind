namespace MeetMind.Application.DTOs.Meetings;

public class TranscriptEntryDto
{
    public int Id { get; set; }
    public string SpeakerName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
}
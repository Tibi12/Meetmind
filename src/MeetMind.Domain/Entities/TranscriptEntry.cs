using MeetMind.Domain.Common;

namespace MeetMind.Domain.Entities;

public class TranscriptEntry : BaseEntity
{
    public int MeetingId { get; set; }
    public string SpeakerName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }

    public Meeting? Meeting { get; set; }
}
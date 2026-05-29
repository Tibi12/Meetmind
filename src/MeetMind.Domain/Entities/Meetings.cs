using MeetMind.Domain.Common;

namespace MeetMind.Domain.Entities;

public class Meeting : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string RawTranscript { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<TranscriptEntry> TranscriptEntries { get; set; } = new List<TranscriptEntry>();
}
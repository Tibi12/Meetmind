using MeetMind.Domain.Common;

namespace MeetMind.Domain.Entities;

public class ActionItem : BaseEntity
{
    public int MeetingId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string TaskDescription { get; set; } = string.Empty;
    public string? DueText { get; set; }
    public string RawMatchedText { get; set; } = string.Empty;

    public Meeting? Meeting { get; set; }
}
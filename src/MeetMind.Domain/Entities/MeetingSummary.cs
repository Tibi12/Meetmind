using MeetMind.Domain.Common;

namespace MeetMind.Domain.Entities;

public class MeetingSummary : BaseEntity
{
    public int MeetingId { get; set; }
    public string SummaryText { get; set; } = string.Empty;

    public Meeting? Meeting { get; set; }
}
using MeetMind.Domain.Common;

namespace MeetMind.Domain.Entities;

public class DecisionItem : BaseEntity
{
    public int MeetingId { get; set; }
    public string DecisionText { get; set; } = string.Empty;

    public Meeting? Meeting { get; set; }
}
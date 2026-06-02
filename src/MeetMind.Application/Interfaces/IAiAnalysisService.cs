using MeetMind.Application.DTOs.Meetings;

namespace MeetMind.Application.Interfaces;

public interface IAiAnalysisService
{
    Task<AiMeetingAnalysisDto> AnalyzeMeetingAsync(string transcript);
}
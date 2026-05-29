using MeetMind.Application.DTOs.Meetings;

namespace MeetMind.Application.Interfaces;

public interface IMeetingService
{
    Task<MeetingDto> CreateAsync(CreateMeetingRequestDto request);
    Task<List<MeetingDto>> GetAllAsync();
    Task<MeetingDto?> GetByIdAsync(int id);
}
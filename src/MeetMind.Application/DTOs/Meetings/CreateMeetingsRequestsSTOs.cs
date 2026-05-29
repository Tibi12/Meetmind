namespace MeetMind.Application.DTOs.Meetings;

public class CreateMeetingRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string RawTranscript { get; set; } = string.Empty;
}
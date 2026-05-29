using System.Text.RegularExpressions;
using MeetMind.Application.DTOs.Meetings;
using MeetMind.Application.Interfaces;
using MeetMind.Domain.Entities;
using MeetMind.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MeetMind.Infrastructure.Services;

public class MeetingService : IMeetingService
{
    private readonly ApplicationDbContext _dbContext;

    public MeetingService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MeetingDto> CreateAsync(CreateMeetingRequestDto request)
    {
        var meeting = new Meeting
        {
            Title = request.Title,
            RawTranscript = request.RawTranscript,
            CreatedAtUtc = DateTime.UtcNow
        };

        var entries = ParseTranscript(request.RawTranscript);

        foreach (var entry in entries)
        {
            meeting.TranscriptEntries.Add(entry);
        }

        _dbContext.Meetings.Add(meeting);
        await _dbContext.SaveChangesAsync();

        return new MeetingDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            RawTranscript = meeting.RawTranscript,
            CreatedAtUtc = meeting.CreatedAtUtc,
            TranscriptEntries = meeting.TranscriptEntries
                .OrderBy(x => x.SequenceNumber)
                .Select(x => new TranscriptEntryDto
                {
                    Id = x.Id,
                    SpeakerName = x.SpeakerName,
                    Content = x.Content,
                    SequenceNumber = x.SequenceNumber
                })
                .ToList()
        };
    }

    public async Task<List<MeetingDto>> GetAllAsync()
    {
        return await _dbContext.Meetings
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new MeetingDto
            {
                Id = x.Id,
                Title = x.Title,
                RawTranscript = x.RawTranscript,
                CreatedAtUtc = x.CreatedAtUtc,
                TranscriptEntries = x.TranscriptEntries
                    .OrderBy(t => t.SequenceNumber)
                    .Select(t => new TranscriptEntryDto
                    {
                        Id = t.Id,
                        SpeakerName = t.SpeakerName,
                        Content = t.Content,
                        SequenceNumber = t.SequenceNumber
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<MeetingDto?> GetByIdAsync(int id)
    {
        var meeting = await _dbContext.Meetings
            .Include(x => x.TranscriptEntries)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (meeting is null) return null;

        return new MeetingDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            RawTranscript = meeting.RawTranscript,
            CreatedAtUtc = meeting.CreatedAtUtc,
            TranscriptEntries = meeting.TranscriptEntries
                .OrderBy(x => x.SequenceNumber)
                .Select(x => new TranscriptEntryDto
                {
                    Id = x.Id,
                    SpeakerName = x.SpeakerName,
                    Content = x.Content,
                    SequenceNumber = x.SequenceNumber
                })
                .ToList()
        };
    }

    private static List<TranscriptEntry> ParseTranscript(string rawTranscript)
    {
        var result = new List<TranscriptEntry>();

        if (string.IsNullOrWhiteSpace(rawTranscript))
            return result;

        var lines = rawTranscript
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        var regex = new Regex(@"^(?<speaker>[^:]+):\s*(?<content>.+)$");

        for (int i = 0; i < lines.Count; i++)
        {
            var line = lines[i];
            var match = regex.Match(line);

            if (match.Success)
            {
                result.Add(new TranscriptEntry
                {
                    SpeakerName = match.Groups["speaker"].Value.Trim(),
                    Content = match.Groups["content"].Value.Trim(),
                    SequenceNumber = i + 1
                });
            }
            else
            {
                result.Add(new TranscriptEntry
                {
                    SpeakerName = "Unknown",
                    Content = line,
                    SequenceNumber = i + 1
                });
            }
        }

        return result;
    }
}
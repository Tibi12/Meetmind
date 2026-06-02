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
    private readonly IAiAnalysisService _aiAnalysisService;


    public MeetingService(ApplicationDbContext dbContext,  IAiAnalysisService aiAnalysisService)
    {
        _dbContext = dbContext;
        _aiAnalysisService = aiAnalysisService;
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

        var aiAnalysis = await _aiAnalysisService.AnalyzeMeetingAsync(request.RawTranscript);

        foreach (var item in aiAnalysis.ActionItems)
        {
            meeting.ActionItems.Add(new ActionItem
            {
                OwnerName = item.Owner,
                TaskDescription = item.Task,
                DueText = item.Deadline,
                RawMatchedText = item.Task
            });
        }

        foreach (var decision in aiAnalysis.Decisions)
        {
            meeting.Decisions.Add(new DecisionItem
            {
                DecisionText = decision
            });
        }

        meeting.Summary = new MeetingSummary
        {
            SummaryText = aiAnalysis.Summary
        };

        _dbContext.Meetings.Add(meeting);
        await _dbContext.SaveChangesAsync();

        return MapToDto(meeting);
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

        var text = rawTranscript
            .Replace("\r\n", "\n")
            .Replace("\r", "\n")
            .Trim();

        var speakerRegex = new Regex(
            @"(?<speaker>[A-Z][a-zA-Z0-9\s]{0,40}):\s*(?<content>.*?)(?=(?:\s+[A-Z][a-zA-Z0-9\s]{0,40}:)|$)",
            RegexOptions.Singleline
        );

        var matches = speakerRegex.Matches(text);

        if (matches.Count > 0)
        {
            int sequence = 1;

            foreach (Match match in matches)
            {
                var speaker = match.Groups["speaker"].Value.Trim();
                var content = match.Groups["content"].Value.Trim();

                if (!string.IsNullOrWhiteSpace(content))
                {
                    result.Add(new TranscriptEntry
                    {
                        SpeakerName = speaker,
                        Content = content,
                        SequenceNumber = sequence++
                    });
                }
            }

            return result;
        }

        // fallback if no speaker format exists
        var sentences = Regex.Split(text, @"(?<=[.!?])\s+");

        for (int i = 0; i < sentences.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(sentences[i]))
            {
                result.Add(new TranscriptEntry
                {
                    SpeakerName = "Unknown",
                    Content = sentences[i].Trim(),
                    SequenceNumber = i + 1
                });
            }
        }

        return result;
    }
    private static MeetingDto MapToDto(Meeting meeting)
    {
    return new MeetingDto
    {
        Id = meeting.Id,
        Title = meeting.Title,
        RawTranscript = meeting.RawTranscript,
        CreatedAtUtc = meeting.CreatedAtUtc,
        SummaryText = meeting.Summary?.SummaryText ?? "",

        TranscriptEntries = meeting.TranscriptEntries
            .OrderBy(x => x.SequenceNumber)
            .Select(x => new TranscriptEntryDto
            {
                Id = x.Id,
                SpeakerName = x.SpeakerName,
                Content = x.Content,
                SequenceNumber = x.SequenceNumber
            })
            .ToList(),

        ActionItems = meeting.ActionItems
            .Select(x => new ActionItemDto
            {
                Id = x.Id,
                OwnerName = x.OwnerName,
                TaskDescription = x.TaskDescription,
                DueText = x.DueText
            })
            .ToList(),

        Decisions = meeting.Decisions
            .Select(x => new DecisionItemDto
            {
                Id = x.Id,
                DecisionText = x.DecisionText
            })
            .ToList()
    };
    }
}
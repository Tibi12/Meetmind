using MeetMind.Application.DTOs.Meetings;
using MeetMind.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MeetMind.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeetingsController : ControllerBase
{
    private readonly IMeetingService _meetingService;

    public MeetingsController(IMeetingService meetingService)
    {
        _meetingService = meetingService;
    }

    [HttpPost]
    public async Task<ActionResult<MeetingDto>> Create([FromBody] CreateMeetingRequestDto request)
    {
        var result = await _meetingService.CreateAsync(request);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<MeetingDto>>> GetAll()
    {
        var result = await _meetingService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MeetingDto>> GetById(int id)
    {
        var result = await _meetingService.GetByIdAsync(id);

        if (result is null)
            return NotFound();

        return Ok(result);
    }
}
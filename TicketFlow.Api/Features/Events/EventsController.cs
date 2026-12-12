using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace TicketFlow.Api.Features.Events;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public EventsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllEventsQuery());
        return Ok(result.Data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetEventByIdQuery(id));
        if (result.IsFailure)
            return NotFound(new { Error = result.ErrorMessage });

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEventRequestDto requestDto)
    {
        var command = _mapper.Map<CreateEventCommand>(requestDto);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new { Error = result.ErrorMessage });

        return CreatedAtAction(nameof(GetById), new { id = result.Data }, new { EventId = result.Data });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEventRequestDto requestDto)
    {
        if (id != requestDto.Id)
            return BadRequest(new { Error = "URL'deki ID ile gövdedeki ID uyuşmuyor." });

        var command = _mapper.Map<UpdateEventCommand>(requestDto);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return NotFound(new { Error = result.ErrorMessage });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteEventCommand(id));

        if (result.IsFailure)
            return NotFound(new { Error = result.ErrorMessage });

        return NoContent();
    }
}
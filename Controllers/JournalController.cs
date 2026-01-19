using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValetaxTest.Data;
using ValetaxTest.DTOs;

namespace ValetaxTest.Controllers;

[ApiController]
[Route("api.user.journal")]
[Authorize]
public class JournalController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public JournalController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("getRange")]
    public async Task<ActionResult<MRange<MJournalInfo>>> GetRange(
        [FromQuery] int skip,
        [FromQuery] int take,
        [FromBody] VJournalFilter? filter)
    {
        var query = _context.ExceptionLogs.AsQueryable();

        // Apply filters
        if (filter != null)
        {
            if (filter.From.HasValue)
            {
                query = query.Where(e => e.CreatedAt >= filter.From.Value);
            }

            if (filter.To.HasValue)
            {
                query = query.Where(e => e.CreatedAt <= filter.To.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(e =>
                    e.Message.Contains(filter.Search) ||
                    e.ExceptionType.Contains(filter.Search) ||
                    e.RequestPath.Contains(filter.Search));
            }
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(e => new MJournalInfo
            {
                Id = e.Id,
                EventId = e.EventId,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync();

        return Ok(new MRange<MJournalInfo>
        {
            Skip = skip,
            Count = totalCount,
            Items = items
        });
    }

    [HttpPost("getSingle")]
    public async Task<ActionResult<MJournal>> GetSingle([FromQuery] long id)
    {
        var log = await _context.ExceptionLogs.FindAsync(id);

        if (log == null)
        {
            return NotFound();
        }

        var result = new MJournal
        {
            Id = log.Id,
            EventId = log.EventId,
            CreatedAt = log.CreatedAt,
            Text = $"Exception: {log.ExceptionType}\n" +
                   $"Message: {log.Message}\n" +
                   $"Method: {log.RequestMethod}\n" +
                   $"Path: {log.RequestPath}\n" +
                   $"Query: {log.QueryParameters}\n" +
                   $"Body: {log.BodyParameters}\n" +
                   $"StackTrace: {log.StackTrace}"
        };

        return Ok(result);
    }
}

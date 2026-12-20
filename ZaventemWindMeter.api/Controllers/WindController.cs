using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZaventemWindMeter.api.Data;
using ZaventemWindMeter.api.DTOs;

namespace ZaventemWindMeter.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WindController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WindController(AppDbContext dbContext) 
        {
            _context = dbContext;
        }

        [HttpGet("latest")]
        public async Task<ActionResult<WindReadingDto>> GetLatest() 
        {
            var latest = await _context.WindReadings
                .AsNoTracking()
                .OrderByDescending(w => w.RecordedAt)
                .Select(w => new WindReadingDto
                {
                    RecordedAt = w.RecordedAt,
                    WindSpeedKmh = w.WindSpeedKmh,
                    WindGustKmh = w.WindGustKmh,
                    WindDirectionDegrees = w.WindDirectionDegrees
                })
                .FirstOrDefaultAsync();

            return latest is null ? NotFound() : Ok(latest);
        }

        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<WindReadingDto>>> GetHistory([FromQuery] int days = 7) 
        {
            var validDays = Math.Clamp(days, 1, 31);
            var since = DateTime.UtcNow.AddDays(-validDays);

            var history = await _context.WindReadings
                .AsNoTracking()
                .Where(w => w.RecordedAt >= since)
                .OrderBy(w => w.RecordedAt)
                .Select(w => new WindReadingDto
                {
                    RecordedAt = w.RecordedAt,
                    WindSpeedKmh = w.WindSpeedKmh,
                    WindGustKmh = w.WindGustKmh,
                    WindDirectionDegrees = w.WindDirectionDegrees
                })
                .ToListAsync();

            return Ok(history);
        }
    }
}

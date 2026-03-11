using InfoTrackAssignment.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;

namespace InfoTrackAssignment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScrapeController : ControllerBase
    {
        public IScrapeService _scrapeService { get; set; }
        public ScrapeController(IScrapeService scrapeService)
        {
            _scrapeService = scrapeService;
        }

        [HttpGet("GetSolicitorsScrapeByCounty")]
        public async Task<ActionResult<List<Solicitor>>> GetSolicitorsScrapeByCounty([FromQuery] string county, [FromQuery] bool refresh = false)
        {
            try
            {
                if (string.IsNullOrEmpty(county))
                {
                    return BadRequest("County cant be null");
                }

                var scrapeResponse = await _scrapeService.GetScapedSolicitorsByCounty(county, refresh);

                return Ok(scrapeResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
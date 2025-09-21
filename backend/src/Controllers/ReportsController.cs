using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApuestasDeportivasApp.Services;

namespace ApuestasDeportivasApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateReport([FromBody] ReportRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid report request.");
            }

            var report = await _reportService.CreateReport(request);
            if (report == null)
            {
                return NotFound("Report could not be generated.");
            }

            return Ok(report);
        }
    }

    public class ReportRequest
    {
        public string UserId { get; set; }
        public string DateRange { get; set; }
    }
}
using Microsoft.AspNetCore.Mvc;
using MessengerApp.Services;
using System.Text.Json;

namespace MessengerApp.Controllers
{
    [ApiController]
    [Route("reports")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService service;

        public ReportsController(ReportService service)
        {
            this.service = service;
        }

        [HttpPost]
        public IActionResult CreateReport([FromBody] JsonElement data)
        {
            try
            {
                return Ok(service.CreateReport(
                        data.GetProperty("messageId").GetInt32(),
                        data.GetProperty("reason").GetString()));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
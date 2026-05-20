using Microsoft.AspNetCore.Mvc;
using MessengerApp.Services;

namespace MessengerApp.Controllers
{
    [ApiController]
    [Route("moderation")]
    public class ModerationController : ControllerBase
    {
        private readonly ModerationService service;

        public ModerationController(ModerationService service)
        {
            this.service = service;
        }

        [HttpPost("hide/{id}")]
        public IActionResult HideMessage(int id)
        {
            try
            {
                service.HideMessage(id);
                return Ok("Message hidden");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using MessengerApp.Services;
using System.Text.Json;

namespace MessengerApp.Controllers
{
    [ApiController]
    [Route("messages")]
    public class MessagesController : ControllerBase
    {
        private readonly MessageService service;

        public MessagesController(MessageService service)
        {
            this.service = service;
        }

        [HttpPost]
        public IActionResult SendMessage([FromBody] JsonElement data)
        {
            try
            {
                var message = service.SendMessage(
                    data.GetProperty("conversationId").GetInt32(),
                    data.GetProperty("senderId").GetInt32(),
                    data.GetProperty("text").GetString());

                return Ok(message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
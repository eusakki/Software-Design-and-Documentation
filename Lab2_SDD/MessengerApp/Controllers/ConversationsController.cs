using MessengerApp.Data;
using MessengerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace MessengerApp.Controllers
{
    [ApiController]
    [Route("conversations")]
    public class ConversationsController : ControllerBase
    {
        private readonly AppDbContext context;

        public ConversationsController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public IActionResult CreateConversation()
        {
            var conversation = new Models.Conversation();

            context.Conversations.Add(conversation);
            context.SaveChanges();
            return Ok(conversation);
        }

        [HttpGet("{id}/messages")]
        public IActionResult GetMessages(int id, [FromServices] MessageService service)
        {
            try
            {
                return Ok(service.GetMessages(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
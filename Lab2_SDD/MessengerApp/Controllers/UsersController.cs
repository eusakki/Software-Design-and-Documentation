using Microsoft.AspNetCore.Mvc;
using MessengerApp.Data;
using MessengerApp.Models;

namespace MessengerApp.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext context;

        public UsersController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            context.Users.Add(user);
            context.SaveChanges();
            return Ok(user);
        }
    }
}
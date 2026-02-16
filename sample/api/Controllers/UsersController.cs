using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using sample.api.Data;

namespace sample.api.Controllers
{
    public class UsersController:ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users=_context.Users.ToList();
            return Ok(users);
        }
    }
}

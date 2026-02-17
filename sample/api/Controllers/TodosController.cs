using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sample.api.Data;
using sample.api.Models;

namespace sample.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController(AppDbContext context):ControllerBase
    {

        [HttpGet("persons")]
        public async Task<ActionResult<IEnumerable<Person>>> GetPerson()
        {

            return await context.people.AsNoTracking().ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Person>> PostPerson(Person person)
        {
            context.people.Add(person);
            await context.SaveChangesAsync();
            return Ok(person);
        }

        private ActionResult<Person> Ok(Person person)
        {
            throw new NotImplementedException();
        }
    }
}

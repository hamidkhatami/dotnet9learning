using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sample.api.Data;
using sample.api.Models;
using System.Data;

namespace sample.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController(AppDbContext context, IDbConnection db) : ControllerBase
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
        // گرفتن لیست تمام افراد به همراه سفارش‌هایشان (JOIN)
        [HttpGet("with-orders")]
        public async Task<IActionResult> GetPeopleWithOrders()
        {
            var result = await context.people
                .Include(p => p.Orders) // عملیات JOIN در اینجا اتفاق می‌افتد
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    TotalOrders = p.Orders.Count,
                    Orders = p.Orders.Select(o => new { o.ProductName, o.Price })
                })
                .ToListAsync();

            return Ok(result);
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var sql = "SELECT \"Id\",\"Name\", \"Price\" FROM people";
            var result = await db.QueryAsync<Person>(sql);
            return Ok(result);
        }

    }

}

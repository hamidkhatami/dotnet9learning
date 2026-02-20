using System.ComponentModel.DataAnnotations.Schema;

namespace sample.api.Models
{
    public class Person
    {
        //[Column("id")]
        public long Id { get; set; }
        //[Column("name")]
        public required string Name { get; set; }
        //[Column("price")]
        public long Price { get; set; }
        public List<Order> Orders { get; set; } = new();
    }
}

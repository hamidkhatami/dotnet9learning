namespace sample.api.Models
{
    public class Order
    {
        public long Id { get; set; }
        public required string ProductName { get; set; }
        public decimal Price { get; set; }

        // کلید خارجی به جدول People
        public long PersonId { get; set; }

        // خاصیت پیمایشی (برای Join در کد)
        public Person? Person { get; set; }
    }
}

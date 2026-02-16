using System;
using System.Collections.Generic;
using System.Text;

namespace sample.api.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string Name { get; set; } = String.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DateTime { get; set; }
    }
}

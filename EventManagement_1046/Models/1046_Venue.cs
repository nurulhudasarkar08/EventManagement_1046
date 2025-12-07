using System.ComponentModel.DataAnnotations;

namespace EventManagement_1046.Models
{
    public class Venue1046
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public bool HasParking { get; set; }

        public string? ContactEmail { get; set; }
    }
}

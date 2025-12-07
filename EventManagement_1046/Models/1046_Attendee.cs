using System.ComponentModel.DataAnnotations;

namespace EventManagement_1046.Models
{
    public class Attendee1046
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }

        public int EventId { get; set; }

        public bool IsCheckedIn { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace EventManagement_1046.Models
{
    public class Event1046
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        public bool IsCanceled { get; set; }

        public int VenueId { get; set; }

        public string? Notes { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    // This is a simple lookup/reference table.
    // It holds a fixed list of event categories (Corporate, Sports, etc.)
    // Other tables reference it by ID — they don't store the name directly.
    // This is called "normalisation" — you store the category name in ONE place
    // and everything else just points to it. If you ever rename "Corporate" to
    // "Business", you change it once here and it updates everywhere.

    public class EventType
    {
        [Key]
        public int EventTypeId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Event Type")]
        public string Name { get; set; } = string.Empty;

        // Navigation property — one EventType can belong to many Events
        public virtual ICollection<Event>? Events { get; set; } = new List<Event>();
    }
}
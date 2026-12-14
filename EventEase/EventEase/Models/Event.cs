using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    /* This file defines what an "Event" looks like in the database.
       IMPORTANT: Notice there is NO VenueId here.
       That is intentional — the brief says events can be created
       before a venue is available. The venue gets linked at booking time. */

    public class Event : IValidatableObject
    {
        [Key]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(100)]
        [Display(Name = "Event Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date")]
        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [Display(Name = "End Date")]
        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string? ImageUrl { get; set; }

        // NEW: Foreign key pointing to the EventType lookup table.
        // int? means nullable — an event doesn't HAVE to have a type assigned.
        // This prevents the migration from breaking your existing seeded events.
        [Display(Name = "Event Type")]
        public int? EventTypeId { get; set; }

        // NEW: Navigation property — EF Core uses this to do the JOIN automatically
        // when you call .Include(e => e.EventType) in your controller.
        [ForeignKey("EventTypeId")]
        public virtual EventType? EventType { get; set; }

        public virtual ICollection<Booking>? Bookings { get; set; } = new List<Booking>();

        // Validates that EndDate is after StartDate
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "The End Date must be after the Start Date.",
                    new[] { nameof(EndDate) }

                /*
                 * Used Data Annotations here to handle the server-side validation. Making sure 
                 * the data structure is solid at the model level is a really important step before 
                 * deploying robust applications to an Azure PaaS environment.
                 *
                 * In-text Citation: (Mrzyglod, 2022)
                 *
                 * Reference List:
                 * Mrzyglod, K., 2022. Azure for developers: Implement rich Azure PaaS ecosystems 
                 * using containers, serverless services, and storage solutions. Birmingham: Packt 
                 * Publishing.
                 */

                );
            }
        }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        [ForeignKey("Venue")]
        public int VenueId { get; set; }
        public Venue? Venue { get; set; }

        [Required]
        [ForeignKey("Event")]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer Email is required")]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer Phone is required")]
        public string CustomerPhone { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string Status { get; set; } = "Pending";
    }
}
        

          /*
          * used Data Annotations here to handle the server-side validation. Making sure 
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

                
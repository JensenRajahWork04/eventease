using System.ComponentModel.DataAnnotations;
// This file defines what a "Venue" looks like in the database.
// Each property becomes a column in the Venues table.



namespace EventEase.Models
{
    public class Venue
    {
        // Primary Key — EF Core auto-increments this
        [Key]
        public int VenueId { get; set; }

        // [Required] means this cannot be left blank
        // [StringLength(100)] limits to 100 characters
        // [Display(Name = "...")] controls the label shown on screen
        [Required(ErrorMessage = "Venue name is required.")]


        [StringLength(100)]
        [Display(Name = "Venue Name")]


        public string Name { get; set; } = 
            string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        // [Range] ensures Capacity is at least 1
        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 100000, ErrorMessage = "Capacity must be at least 1.")]
        public int Capacity { get; set; }


        // ? means this field is optional (nullable)
        [StringLength(500)]
        public string? Description { get; set; }


        // [Url] validates that the input is a proper web address
        [Display(Name = "Image URL")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string? ImageUrl { get; set; }


        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = 
            true;

        // Navigation property — this is how EF Core knows

        // a Venue can have many Bookings linked to it

        // The ? tells .NET: "It's okay if this is null during creation!"
        public virtual ICollection<Booking>? Bookings { get; set; } = new List<Booking>();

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

    }
}
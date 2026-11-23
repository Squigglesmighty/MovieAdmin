using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieAdmin.Models
{
    public class CriticReview
    {
        public int Id { get; set; }

        // Foreign Key
        [Display(Name = "Movie")]
        public int MovieId { get; set; }

        // navigation property
        [ValidateNever]
        public Movie Movie { get; set; } = null!;

        [Required]
        [MaxLength(2000)]
        [Display(Name = "Review")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Display(Name = "Published")]
        public bool IsPublished { get; set; }

        // Auth0 user id of the critic, set in the controller (links to UserSnapshot)
        [ValidateNever]
        public string CreatedBy { get; set; } = string.Empty;

        // navigation property to the user who wrote it
        [ForeignKey(nameof(CreatedBy))]
        [ValidateNever]
        public UserSnapshot Creator { get; set; } = null!;

        [Display(Name = "Created")]
        public DateTime CreatedDate { get; set; }
    }
}

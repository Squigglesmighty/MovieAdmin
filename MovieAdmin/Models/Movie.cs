using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MovieAdmin.Models
{
    public class Movie
    {
        public int Id { get; set; }

        //Foreign Key
        [Display(Name = "Genre")]
        public int GenreId { get; set; }

        // navigation property

        [ValidateNever]
        public Genre Genre { get; set; } = null!;

        [Display(Name = "Audience Rating")]
        public int AudienceRatingId { get; set; }

        [ValidateNever]
        public AudienceRating AudienceRating { get; set; } = null!;

        // navigation property
        [ValidateNever]
        public List<CriticReview> CriticReviews { get; set; } = new List<CriticReview>();



        [Display(Name ="Title")]
        [MaxLength(500)]
        [Required]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Required]
        public string Synopsis { get; set; } = string.Empty;

        [Required]
        public int Runtime { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        [Display(Name = "Released")]
        [Required]
        public DateTime ReleaseDate { get; set; }

        public string? ImageUrl { get; set; }

    }
}

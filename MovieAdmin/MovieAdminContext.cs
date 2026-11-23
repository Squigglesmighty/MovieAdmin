using Microsoft.EntityFrameworkCore;
using MovieAdmin.Models;

public class MovieAdminContext(DbContextOptions<MovieAdminContext> options) : DbContext(options)
{
    public DbSet<MovieAdmin.Models.Movie> Movie { get; set; } = default!;
    public DbSet<MovieAdmin.Models.Genre> Genre { get; set; } = default!;
    public DbSet<MovieAdmin.Models.AudienceRating> AudienceRating { get; set; } = default!;
    public DbSet<UserSnapshot> UserSnapshot { get; set; } = default!;
    public DbSet<MovieAdmin.Models.CriticReview> CriticReview { get; set; } = default!;
}

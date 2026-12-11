using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Data.DatabaseContext
{
    /// <summary>
    /// Represents the application's database context and provides access to its entity sets.
    /// </summary>
    /// <param name="options">The options used to configure the database context.</param>
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
    }
}
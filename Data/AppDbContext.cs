using Microsoft.EntityFrameworkCore;
using PUPalit.Models;

namespace PUPalit.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Listing> Listings => Set<Listing>();
}
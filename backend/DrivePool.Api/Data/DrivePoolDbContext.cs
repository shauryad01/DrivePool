using Microsoft.EntityFrameworkCore;
using DrivePool.Api.Models;

namespace DrivePool.Api.Data;

public class DrivePoolDbContext : DbContext
{
    public DrivePoolDbContext(
        DbContextOptions<DrivePoolDbContext> options)
        : base(options)
    {
    }

    public DbSet<StoredFile> StoredFiles { get; set; }
}
using JwtMusicNight.WebApi.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JwtMusicNight.WebApi.Context
{
    public class JwtContext: IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;initial " +
                "catalog=JwtMusicNightDb;integrated security=true;trust server certificate=true");
        }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Song> Songs { get; set; }

    }
}

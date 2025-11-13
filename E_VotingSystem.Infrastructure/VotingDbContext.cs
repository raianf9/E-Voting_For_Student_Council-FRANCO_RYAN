using Microsoft.EntityFrameworkCore;
using E_VotingSystem.Infrastructure.Entities;

namespace E_VotingSystem.Infrastructure
{
    public class VotingDbContext : DbContext
    {
        public VotingDbContext(DbContextOptions<VotingDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Optional: Seed initial users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "admin", Role = Role.Admin },
                new User { Id = 2, Username = "student1", Password = "pass", Role = Role.Student },
                new User { Id = 3, Username = "student2", Password = "pass", Role = Role.Student }
            );

            // Optional: Seed initial candidates
            modelBuilder.Entity<Candidate>().HasData(
                new Candidate { Id = 1, Name = "Tyler Rodriguez", Position = "President" },
                new Candidate { Id = 2, Name = "James Fronda", Position = "President" },
                new Candidate { Id = 3, Name = "DM Alcantara", Position = "Vice President" }
            );

            // Configure Vote entity
            modelBuilder.Entity<Vote>()
                .HasKey(v => v.Id);

            modelBuilder.Entity<Vote>()
                .HasOne<Candidate>()
                .WithMany()
                .HasForeignKey(v => v.CandidateId);

            modelBuilder.Entity<Vote>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(v => v.VoterId);
        }
    }
}

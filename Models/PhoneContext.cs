using Microsoft.EntityFrameworkCore;

namespace PhoneContacts.Models
{
    public class PhoneContext : DbContext
    {
        public PhoneContext(DbContextOptions<PhoneContext> options)
            : base(options)
        { }

        public DbSet<Phone> Phones { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Phone>().HasData(
                new Phone
                {
                    ContactId = 1,
                    Name = "Dolly Parton",
                    PhoneNumber = "515-888-7777",
                    Address = "111 Dolly Way, Ankeny, IA",
                    Note = "Aunt"
                },
                new Phone
                {
                    ContactId = 2,
                    Name = "Michael Jackson",
                    PhoneNumber = "515-444-8888",
                    Address = "100 Wallaby St, Ankeny, IA",
                    Note = "Friend"
                }
             );
        }

        
    }
}

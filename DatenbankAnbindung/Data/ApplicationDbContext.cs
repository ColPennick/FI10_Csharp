using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DatenbankAnbindung.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Hier fügen wir unsere zusätzlichen Datenbanktabellen hinzu
        public virtual DbSet<Product> Products { get; set; } // DB-Tabelle wird "Products" heißen
    }
}

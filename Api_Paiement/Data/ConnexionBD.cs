using Microsoft.EntityFrameworkCore;


namespace Api_Paiement.Data
{
    public class ConnexionBD: DbContext
    {
        public ConnexionBD(DbContextOptions<ConnexionBD> options) : base(options)
        {

        }

        public DbSet<Paiement> paie { get; set; }
    }
}

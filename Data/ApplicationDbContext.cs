using MC_Parcial1_GestionTalleres.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MC_Parcial1_GestionTalleres.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TallerModel> Talleres { get; set; }
        public DbSet<ParticipanteModel> Participantes { get; set; }
        public DbSet<InscripcionModel> Inscripciones { get; set; }
    }
}

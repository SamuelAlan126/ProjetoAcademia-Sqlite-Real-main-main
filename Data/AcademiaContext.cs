using Microsoft.EntityFrameworkCore;
using AcademiaAPI.Models;

namespace AcademiaAPI.Data
{
    public class AcademiaContext : DbContext
    {
        public AcademiaContext(DbContextOptions<AcademiaContext> options) : base(options) { }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Plano> Planos { get; set; }
        public DbSet<Checkin> Checkins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aluno -> Plano (FK)
            modelBuilder.Entity<Aluno>()
                .HasOne(static a => a.Plano)
                .WithMany() // ou .WithMany(p => p.Alunos) se existir coleção
                .HasForeignKey(static a => a.PlanoId);

            // Checkin -> Aluno (FK)
            modelBuilder.Entity<Checkin>()
                .HasOne(static c => c.Aluno)
                .WithMany() // ou .WithMany(a => a.Checkins) se quiser a coleção no Aluno
                .HasForeignKey(static c => c.AlunoId)
                .OnDelete(DeleteBehavior.Restrict); // evita cascade indesejada
        }
    }
}

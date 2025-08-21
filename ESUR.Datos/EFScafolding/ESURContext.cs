using ESUR.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ESUR.Datos.EFScafolding
{
    public class ESURContext : DbContext
    {
        // IMPORTANTE: usar el tipo genérico con el propio contexto
        public ESURContext(DbContextOptions<ESURContext> options) : base(options) { }

        // DbSets del challenge (podés agregar más luego)
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<PublicacionImagen> PublicacionImagenes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Si querés forzar DeleteBehavior.Restrict global:
            // foreach (var fk in modelBuilder.Model.GetEntityTypes()
            //     .SelectMany(t => t.GetForeignKeys())
            //     .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade))
            // {
            //     fk.DeleteBehavior = DeleteBehavior.Restrict;
            // }
        }
    }
}

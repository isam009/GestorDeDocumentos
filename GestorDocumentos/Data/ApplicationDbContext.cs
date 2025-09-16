using GestorDocumentos.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorDocumentos.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        //Agregar los modelos aquí (Cada modelo corresponde a una tabla en la BD)
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Documento> Documentos { get; set; }
    }
}

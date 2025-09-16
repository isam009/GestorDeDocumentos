using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestorDocumentos.Models
{
    public class Documento
    {
        [Key]
        public int IdDocumento { get; set; }

        [ForeignKey("IdCliente")]
        public int IdCliente { get; set; }

        public string? NombreDocumento { get; set; }

        public string? TipoDocumento { get; set; }

        public required string? RutaArchivo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}

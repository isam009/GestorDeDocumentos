namespace GestorDocumentos.Models
{
    public class DocumentoClienteViewModel
    {
        public Cliente Cliente { get; set; } = new Cliente
        {
            Nombre = string.Empty,
            Telefono = string.Empty,
            Celular = string.Empty,
            Sexo = string.Empty,
            Estado = string.Empty
        };
        public Documento Documento { get; set; } = new Documento
        {
            NombreDocumento = string.Empty,
            TipoDocumento = string.Empty,
            RutaArchivo = string.Empty
        };
        public IFormFile? ArchivoPdf { get; set; }
    }
}

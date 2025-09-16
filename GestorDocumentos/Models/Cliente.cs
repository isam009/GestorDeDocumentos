using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GestorDocumentos.Models
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El Nombre es obligatorio")]
        public required string Nombre { get; set; }

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }

        [Required(ErrorMessage = "El Celular es obligatorio")]
        public required string Celular { get; set; }

        [BindProperty, Required(ErrorMessage = "El Sexo es obligatorio")]               
        public required string Sexo { get; set; } = "No especificado";
        public string[] Sexos = new[] { "Hombre", "Mujer", "No especificado" };

        [BindProperty, Required(ErrorMessage = "El Estado es obligatorio")]
        public required string Estado { get; set; }
        public string[] Estados = new[] { "Activo", "Inactivo"};

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}

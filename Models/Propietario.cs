using System.ComponentModel.DataAnnotations;

namespace InmobiliariaApp.Models
{
    public class Propietario
    {
        public int Id { get; set; }

        [Required] public string DNI { get; set; }
        [Required] public string Nombre { get; set; }
        [Required] public string Apellido { get; set; }

        public string Telefono { get; set; }

        [EmailAddress] public string Email { get; set; }

        public string Domicilio { get; set; }
    }
}

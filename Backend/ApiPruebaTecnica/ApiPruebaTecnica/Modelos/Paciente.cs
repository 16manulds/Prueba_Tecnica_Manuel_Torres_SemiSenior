using System.ComponentModel.DataAnnotations;

namespace ApiPruebaTecnica.Modelos
{
    public class Paciente
    {
        [Key]
        public int IdPaciente { get; set; }
        public string? TipoDocumento { get; set; }
        public string? Documento { get; set; }
        public string? NombrePaciente { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? Correo { get; set; }
        public string? Genero { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public int Activo { get; set; }
    }
}

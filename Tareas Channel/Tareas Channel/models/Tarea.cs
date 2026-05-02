using System;
using System.ComponentModel.DataAnnotations;

namespace TareasChannel.Models
{
    public enum EstadoTarea { Pendiente, EnProceso, Finalizada }

    public class Tarea
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; }

        public EstadoTarea Estado { get; set; }

        public DateTime FechaLimite { get; set; }

        // Relación con Usuario
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}

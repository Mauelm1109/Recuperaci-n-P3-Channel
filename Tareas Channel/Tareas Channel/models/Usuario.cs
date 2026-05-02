using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;  // <-- Importante para [Key] y [Required]
using TareasChannel.Models;

namespace TareasChannel.Models
{
    public class Usuario
    {
        [Key]   // Clave primaria
        public int Id { get; set; }

        [Required]   // Campo obligatorio
        public string Nombre { get; set; }

        [Required]   // Campo obligatorio
        public string Password { get; set; }

        // Relación con tareas
        public List<Tarea> Tareas { get; set; }
    }
}


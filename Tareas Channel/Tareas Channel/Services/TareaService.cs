using System.Collections.Generic;
using System.Linq;
using Tareas_Channel.Data;   // Aquí están Usuario y Tarea generados por el EDMX

namespace TareasChannel.Services
{
    public class TareaService
    {
        private readonly TareasChannelEntities _context = new TareasChannelEntities();

        public void Agregar(Tarea tarea)
        {
            _context.Tareas.Add(tarea);
            _context.SaveChanges();
        }

        public List<Tarea> Listar(int usuarioId)
        {
            return _context.Tareas.Where(t => t.UsuarioId == usuarioId).ToList();
        }

        public List<Tarea> FiltrarPorEstado(string estado, int usuarioId)
        {
            return _context.Tareas
                           .Where(t => t.Estado == estado && t.UsuarioId == usuarioId)
                           .ToList();
        }
    }
}
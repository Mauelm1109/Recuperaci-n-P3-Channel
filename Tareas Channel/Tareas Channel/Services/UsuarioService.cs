using System.Linq;
using Tareas_Channel.Data;   // Aquí están Usuario y Tarea generados por el EDMX

namespace TareasChannel.Services
{
    public class UsuarioService
    {
        private readonly TareasChannelEntities _context = new TareasChannelEntities();

        public Usuario Login(string nombre, string password)
        {
            return _context.Usuarios
                           .FirstOrDefault(u => u.Nombre == nombre && u.Password == password);
        }
    }
}

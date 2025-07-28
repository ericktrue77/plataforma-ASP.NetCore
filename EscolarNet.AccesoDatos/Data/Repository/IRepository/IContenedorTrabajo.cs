using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.AccesoDatos.Data.Repository.IRepository
{
    public interface IContenedorTrabajo : IDisposable
    {
        IMateriaRepository Materia {  get; }
        IUsuarioRepository Usuario { get; }
        ICalificacionesRepository Calificaciones { get; }

        void Save();
    }
}

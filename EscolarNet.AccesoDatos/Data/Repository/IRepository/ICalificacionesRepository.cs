using EscolarNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.AccesoDatos.Data.Repository.IRepository
{
   

    public interface ICalificacionesRepository : IRepository<Calificacionees>
    {
        void Update(Calificacionees calificacion);
    }
}

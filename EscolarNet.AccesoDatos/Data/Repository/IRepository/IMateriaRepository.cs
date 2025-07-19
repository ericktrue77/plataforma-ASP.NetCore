using EscolarNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.AccesoDatos.Data.Repository.IRepository
{
    public interface IMateriaRepository : IRepository<Materia>
    {
        void Update(Materia materia);
    }
}

using EscolarNet.AccesoDatos.Data.Repository.IRepository;
using EscolarNet.Data;
using EscolarNet.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.AccesoDatos.Data.Repository
{
    public class CalificacionesRepository : Repository<Calificacionees>, ICalificacionesRepository
    {
        private readonly ApplicationDbContext _db;

        public CalificacionesRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Calificacionees calificacion)
        {
            var objDesdeDb = _db.Calificaciones.FirstOrDefault(c => c.Id == calificacion.Id);
            if (objDesdeDb != null)
            {
                objDesdeDb.IdAlumno = calificacion.IdAlumno;
                objDesdeDb.IdMateria = calificacion.IdMateria;
                objDesdeDb.Valor = calificacion.Valor;

                _db.SaveChanges();
            }
        }
    }
}

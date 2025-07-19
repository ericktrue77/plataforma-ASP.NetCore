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
    public class MateriaRepository : Repository<Materia>, IMateriaRepository
    {
        private readonly ApplicationDbContext _db;
        public MateriaRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Update(Materia materia)
        {
            var objDesdeDb = _db.Materias.FirstOrDefault(s => s.Id == materia.Id);
            objDesdeDb.Nombre_Materia = materia.Nombre_Materia;
            objDesdeDb.Nombre_Carrera = materia.Nombre_Carrera;
            objDesdeDb.Tipo_Materia = materia.Tipo_Materia;
            objDesdeDb.Cuatrimestre_Materia = materia.Cuatrimestre_Materia;
            _db.SaveChanges();
        }
    }
}

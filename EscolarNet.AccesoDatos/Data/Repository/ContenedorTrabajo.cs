using EscolarNet.AccesoDatos.Data.Repository.IRepository;
using EscolarNet.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscolarNet.AccesoDatos.Data.Repository
{
    public class ContenedorTrabajo : IContenedorTrabajo
    {
        private readonly ApplicationDbContext _db;
        public ContenedorTrabajo(ApplicationDbContext db)
        {
            _db = db;
            Materia = new MateriaRepository(_db);
            Usuario = new UsuarioRepository(_db);
            Calificaciones = new CalificacionesRepository(_db);
        }

        public IMateriaRepository Materia { get; private set; }

        public IUsuarioRepository Usuario { get; private set; }
        public ICalificacionesRepository Calificaciones { get; private set; }

        public void Dispose()
        {
            _db.Dispose();
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}

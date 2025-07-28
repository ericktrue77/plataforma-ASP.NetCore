using EscolarNet.AccesoDatos.Data.Repository.IRepository;
using EscolarNet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolarNet.Areas.Admin.Controllers
{


    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class CalificacionesController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;

        public CalificacionesController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        #region API

        [HttpGet]
        public IActionResult EditarCalificacion(int id)
        {
            var calificacion = _contenedorTrabajo.Calificaciones.GetFirstOrDefault(c => c.Id == id);
            if (calificacion == null)
            {
                return NotFound();
            }

            var alumno = _contenedorTrabajo.Usuario.GetFirstOrDefault(u => u.Id == calificacion.IdAlumno);
            var materia = _contenedorTrabajo.Materia.GetFirstOrDefault(m => m.Id == calificacion.IdMateria);

            ViewBag.Alumno = alumno;
            ViewBag.Materia = materia;
            ViewBag.CalificacionId = calificacion.Id;
            ViewBag.ValorActual = calificacion.Valor;

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarCalificacion(int calificacionId, decimal valor)
        {
            if (valor < 0 || valor > 10)
            {
                ModelState.AddModelError("", "El valor debe estar entre 0 y 10.");
            }

            var calificacion = _contenedorTrabajo.Calificaciones.Get(calificacionId);
            if (calificacion == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                calificacion.Valor = valor;
                _contenedorTrabajo.Calificaciones.Update(calificacion);
                _contenedorTrabajo.Save();

                TempData["success"] = "Calificación actualizada correctamente.";
                return RedirectToAction("SeleccionarMateria", new { idAlumno = calificacion.IdAlumno });
            }

            var alumno = _contenedorTrabajo.Usuario.GetFirstOrDefault(u => u.Id == calificacion.IdAlumno);
            var materia = _contenedorTrabajo.Materia.GetFirstOrDefault(m => m.Id == calificacion.IdMateria);

            ViewBag.Alumno = alumno;
            ViewBag.Materia = materia;
            ViewBag.CalificacionId = calificacion.Id;
            ViewBag.ValorActual = calificacion.Valor;

            return View();
        }




        [HttpGet]
        public IActionResult VerCalificaciones(string idAlumno)
        {
            var alumno = _contenedorTrabajo.Usuario.GetFirstOrDefault(u => u.Id == idAlumno);

            if (alumno == null)
                return NotFound();

            ViewBag.IdAlumno = idAlumno;
            ViewBag.NombreAlumno = alumno.Nombre;

            return View();
        }

        [HttpGet]
        public IActionResult GetMateriasCalificadas(string idAlumno)
        {
            if (string.IsNullOrEmpty(idAlumno))
            {
                return Json(new { data = new List<object>() });
            }

            var calificaciones = _contenedorTrabajo.Calificaciones.GetAll(
                c => c.IdAlumno == idAlumno,
                includeProperties: "Materia"
            ).Select(c => new
            {
                c.Id,
                Materia = c.Materia.Nombre_Materia,
                Cuatrimestre = c.Materia.Cuatrimestre_Materia,
                Calificacion = c.Valor
            });

            return Json(new { data = calificaciones });
        }

        [HttpDelete]
        public IActionResult EliminarCalificacion(int id)
        {
            var objFromDb = _contenedorTrabajo.Calificaciones.Get(id);
            if (objFromDb == null)
            {
                return Json(new { success = false, message = "Error eliminando calificación" });
            }

            _contenedorTrabajo.Calificaciones.Remove(objFromDb);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "Calificación eliminada correctamente" });
        }





        [HttpGet]
        public IActionResult Asignar(string idAlumno, int idMateria)
        {
            if (string.IsNullOrEmpty(idAlumno) || idMateria == 0)
            {
                return NotFound();
            }

            var alumno = _contenedorTrabajo.Usuario.GetFirstOrDefault(u => u.Id == idAlumno);
            var materia = _contenedorTrabajo.Materia.GetFirstOrDefault(m => m.Id == idMateria);

            if (alumno == null || materia == null)
            {
                return NotFound();
            }

            ViewBag.Alumno = alumno;
            ViewBag.Materia = materia;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Asignar(string idAlumno, int idMateria, decimal valor)
        {
            if (valor < 0 || valor > 10 || string.IsNullOrEmpty(idAlumno) || idMateria == 0)
            {
                ModelState.AddModelError("", "Datos inválidos.");
            }

            var existe = _contenedorTrabajo.Calificaciones
                .GetFirstOrDefault(c => c.IdAlumno == idAlumno && c.IdMateria == idMateria);

            if (existe != null)
            {
                ModelState.AddModelError("", "Ya existe una calificación para este alumno en esta materia.");
            }

            if (ModelState.IsValid)
            {
                var nueva = new Calificacionees
                {
                    IdAlumno = idAlumno,
                    IdMateria = idMateria,
                    Valor = valor
                };

                _contenedorTrabajo.Calificaciones.Add(nueva);
                _contenedorTrabajo.Save();

                TempData["success"] = "Calificación asignada correctamente.";
                return RedirectToAction("SeleccionarMateria", new { idAlumno = idAlumno });

            }

            ViewBag.Alumno = _contenedorTrabajo.Usuario.GetFirstOrDefault(u => u.Id == idAlumno);
            ViewBag.Materia = _contenedorTrabajo.Materia.GetFirstOrDefault(m => m.Id == idMateria);
            return View();
        }



        [HttpGet]
        public IActionResult SeleccionarMateria(string idAlumno)
        {
            if (string.IsNullOrEmpty(idAlumno))
            {
                return NotFound();
            }

            var alumno = _contenedorTrabajo.Usuario.GetFirstOrDefault(u => u.Id == idAlumno);
            if (alumno == null)
            {
                return NotFound();
            }

            TempData["IdAlumnoSeleccionado"] = alumno.Id;
            TempData["CarreraAlumno"] = alumno.Carrera;

            return View(); // Vista que cargará materias filtradas por JS
        }

        [HttpGet]
        public IActionResult GetMateriasPorCarrera(string carrera, string idAlumno)
        {
            // 1. Todas las materias de esa carrera
            var materiasCarrera = _contenedorTrabajo.Materia
                .GetAll()
                .Where(m => m.Nombre_Carrera == carrera);

            // 2. Ids de materias ya calificadas para ese alumno
            var materiasYaCalificadas = _contenedorTrabajo.Calificaciones
                .GetAll()
                .Where(c => c.IdAlumno == idAlumno)
                .Select(c => c.IdMateria)
                .ToList();

            // 3. Filtra solo las materias que aún NO tienen calificación
            var materiasSinCalificacion = materiasCarrera
                .Where(m => !materiasYaCalificadas.Contains(m.Id))
                .Select(m => new
                {
                    m.Id,
                    m.Nombre_Materia,
                    m.Nombre_Carrera,
                    m.Cuatrimestre_Materia
                });

            return Json(new { data = materiasSinCalificacion });
        }



        [HttpGet]
        public IActionResult GetAll()
        {
            // Solo usuarios con rol Alumno
            var listaUsuarios = _contenedorTrabajo.Usuario.GetAll()
                .Where(u => u.Carrera != null && u.Periodo != null)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Carrera,
                    u.Periodo
                });

            return Json(new { data = listaUsuarios });
        }

        #endregion
    }
}

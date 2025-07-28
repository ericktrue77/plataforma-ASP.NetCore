using EscolarNet.AccesoDatos.Data.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EscolarNet.Areas.Admin.Controllers
{
    [Authorize(Roles = "Alumno")]
    [Area("Alumno")]
    public class CalificacionesAlumnosController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;

        public CalificacionesAlumnosController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("/Areas/Admin/Views/CalificacionesAlumnos/Index.cshtml");

        }

        [HttpGet]
        public IActionResult GetMisCalificaciones()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
            {
                return Unauthorized();
            }

            var idAlumno = claim.Value;

            var calificaciones = _contenedorTrabajo.Calificaciones
                .GetAll(c => c.IdAlumno == idAlumno, includeProperties: "Materia")
                .Select(c => new
                {
                    materia = c.Materia.Nombre_Materia,
                    cuatrimestre = c.Materia.Cuatrimestre_Materia,
                    valor = c.Valor
                });

            return Json(new { data = calificaciones });
        }
    }
}

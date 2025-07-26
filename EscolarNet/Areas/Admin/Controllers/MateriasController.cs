using EscolarNet.AccesoDatos.Data.Repository.IRepository;
using EscolarNet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolarNet.Areas.Admin.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Area("Admin")]
    public class MateriasController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        public MateriasController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Materia materia)
        {
            if (ModelState.IsValid)
            {
                //Logica para guardar en BD
                _contenedorTrabajo.Materia.Add(materia);
                _contenedorTrabajo.Save();
                return RedirectToAction(nameof(Index));
            }

                return View(materia);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Materia materia = new Materia();
            materia = _contenedorTrabajo.Materia.Get(id);
            if (materia == null)
            {
                return NotFound();
            }
            return View(materia);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Materia materia)
        {
            if (ModelState.IsValid)
            {
                //Logica para guardar en BD
                _contenedorTrabajo.Materia.Update(materia);
                _contenedorTrabajo.Save();
                return RedirectToAction(nameof(Index));
            }

            return View(materia);
        }








        #region LLamadas a la API
        [HttpGet]
        public IActionResult GetAll() 
        {
            return Json(new { data = _contenedorTrabajo.Materia.GetAll() });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var objFromDb = _contenedorTrabajo.Materia.Get(id);
            if (objFromDb == null)
            {
                return Json(new { success = false, message = "Error borrando materia" });
            }
            _contenedorTrabajo.Materia.Remove(objFromDb);
            _contenedorTrabajo.Save();
            return Json(new { success = true, message = "materia borrada..." });
        }
        #endregion
    }
}

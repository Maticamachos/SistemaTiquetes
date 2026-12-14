using System;
using System.Web.Mvc;
using STP.DataAccess;
using STP.Services;

namespace MVC.Controllers
{
    public class RolController : Controller
    {
        private readonly RolManager _rolManager;

        public RolController()
        {
            _rolManager = new RolManager();
        }

        public ActionResult Index()
        {
            var roles = _rolManager.GetAllRolesFromDataModel();
            return View(roles);
        }

        public ActionResult Details(int id)
        {
            var rol = _rolManager.GetRolFromID(id);
            if (rol == null)
            {
                return HttpNotFound();
            }

            return View("DetallesRol", rol);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return MostrarFormulario(new STP_ROL(), Array.Empty<int>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            [Bind(Include = "NOMBRE,DESCRIPCION")] STP_ROL rol,
            int[] pantallaIds)
        {
            rol = rol ?? new STP_ROL();
            rol.NOMBRE = rol.NOMBRE?.Trim();
            rol.DESCRIPCION = rol.DESCRIPCION?.Trim();

            if (string.IsNullOrWhiteSpace(rol.NOMBRE))
            {
                ModelState.AddModelError("NOMBRE", "Ingrese el nombre del rol.");
            }
            else if (rol.NOMBRE.Length > 100)
            {
                ModelState.AddModelError("NOMBRE", "El nombre admite hasta 100 caracteres.");
            }

            if (rol.DESCRIPCION != null && rol.DESCRIPCION.Length > 100)
            {
                ModelState.AddModelError("DESCRIPCION", "La descripción admite hasta 100 caracteres.");
            }

            if (!ModelState.IsValid)
            {
                return MostrarFormulario(rol, pantallaIds);
            }

            if (!_rolManager.CrearConPantallas(rol, pantallaIds))
            {
                ModelState.AddModelError("pantallaIds", "Seleccione pantallas válidas.");
                return MostrarFormulario(rol, pantallaIds);
            }

            TempData["Mensaje"] = "Rol creado correctamente.";
            return RedirectToAction("Index");
        }

        private ActionResult MostrarFormulario(STP_ROL rol, int[] pantallaIds)
        {
            ViewBag.Pantallas = new MultiSelectList(
                _rolManager.GetPantallas(),
                "PANTALLA_ID",
                "NOMBRE",
                pantallaIds ?? Array.Empty<int>());

            return View("CrearRol", rol);
        }

        public ActionResult Edit(int id)
        {
            var rol = _rolManager.GetRolFromID(id);
            if (rol == null)
            {
                return HttpNotFound();
            }

            return View("EditRol", rol);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(STP_ROL rol)
        {
            if (ModelState.IsValid)
            {
                var rolInfoBase = _rolManager.GetRolFromID(rol.ROL_ID);
                if (rolInfoBase == null)
                {
                    return HttpNotFound();
                }

                rolInfoBase.NOMBRE = rol.NOMBRE;
                rolInfoBase.DESCRIPCION = rol.DESCRIPCION;

                _rolManager.Update(rolInfoBase);
                TempData["Mensaje"] = "Registro actualizado exitosamente";
                return RedirectToAction("Index");
            }

            return View("EditRol", rol);
        }

        public ActionResult Delete(int id)
        {
            var rol = _rolManager.GetRolFromID(id);
            if (rol == null)
            {
                return HttpNotFound();
            }

            return View("EliminarRol", rol);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _rolManager.Delete(id);
                TempData["Mensaje"] = "Registro eliminado exitosamente";
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo eliminar el registro porque está siendo utilizado por otros registros.";
            }

            return RedirectToAction("Index");
        }
    }
}
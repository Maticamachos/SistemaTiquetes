using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using MVC.ViewModels;
using STP.DataAccess;
using STP.Services;

namespace MVC.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager _userManager = new UserManager();
        private readonly RolManager _rolManager = new RolManager();
        private readonly StatusManager _statusManager = new StatusManager();

        [HttpGet]
        public ActionResult Index()
        {
            return View(_userManager.GetAllUsuariosFromDataModel());
        }

        [HttpGet]
        public ActionResult Create()
        {
            return MostrarFormulario(new EditarUsuarioViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
            [Bind(Exclude = "UsuarioId")] EditarUsuarioViewModel formulario)
        {
            if (formulario == null)
            {
                return new HttpStatusCodeResult(400);
            }

            ValidarRolYEstado(formulario);

            if (!ModelState.IsValid)
            {
                return MostrarFormulario(formulario);
            }

            var usuario = new STP_USUARIO();
            AplicarDatos(usuario, formulario);

            try
            {
                _userManager.Add(usuario);
            }
            catch (DbUpdateException ex) when (EsErrorSql(ex, 2601, 2627))
            {
                ModelState.AddModelError("Correo", "Ya existe un usuario con ese correo.");
                return MostrarFormulario(formulario);
            }
            catch (DbUpdateException ex) when (EsErrorSql(ex, 547))
            {
                ModelState.AddModelError("", "El rol o el estado cambió. Revise la selección.");
                return MostrarFormulario(formulario);
            }

            TempData["Mensaje"] = "Usuario agregado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var usuario = _userManager.GetUsuarioFromID(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            var formulario = new EditarUsuarioViewModel
            {
                UsuarioId = usuario.USUARIO_ID,
                Nombre = usuario.NOMBRE,
                PrimerApellido = usuario.PRIMER_APELLIDO,
                SegundoApellido = usuario.SEGUNDO_APELLIDO,
                Correo = usuario.CORREO,
                RolId = usuario.ROL_ID,
                EstadoId = usuario.ESTADO_ID
            };

            return MostrarFormulario(formulario, usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, EditarUsuarioViewModel formulario)
        {
            if (formulario == null || id != formulario.UsuarioId)
            {
                return new HttpStatusCodeResult(400);
            }

            var usuario = _userManager.GetUsuarioFromID(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            ValidarRolYEstado(formulario);

            if (!ModelState.IsValid)
            {
                return MostrarFormulario(formulario, usuario);
            }

            AplicarDatos(usuario, formulario);

            try
            {
                _userManager.GuardarCambios();
            }
            catch (DbUpdateException ex) when (EsErrorSql(ex, 2601, 2627))
            {
                ModelState.AddModelError("Correo", "Ya existe un usuario con ese correo.");
                return MostrarFormulario(formulario, usuario);
            }
            catch (DbUpdateException ex) when (EsErrorSql(ex, 547))
            {
                ModelState.AddModelError("", "El rol o el estado cambió. Revise la selección.");
                return MostrarFormulario(formulario, usuario);
            }

            TempData["Mensaje"] = "Usuario actualizado correctamente.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var usuario = _userManager.GetUsuarioFromID(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (_userManager.GetUsuarioFromID(id) == null)
            {
                return HttpNotFound();
            }

            try
            {
                _userManager.Delete(id);
                TempData["Mensaje"] = "Usuario eliminado correctamente.";
            }
            catch (DbUpdateException ex) when (EsErrorSql(ex, 547))
            {
                TempData["Error"] =
                    "El usuario tiene tiquetes asociados. Puede cambiar su estado desde Editar.";
            }

            return RedirectToAction("Index");
        }

        private ActionResult MostrarFormulario(
            EditarUsuarioViewModel formulario, STP_USUARIO usuario = null)
        {
            ViewBag.Roles = new SelectList(
                _rolManager.GetAllRolesFromDataModel().OrderBy(r => r.NOMBRE),
                "ROL_ID", "NOMBRE", formulario.RolId);

            ViewBag.Estados = new SelectList(
                _statusManager.GetAllEstadosFromDataModel().OrderBy(e => e.NOMBRE_ESTADO),
                "ESTADO_ID", "NOMBRE_ESTADO", formulario.EstadoId);

            ViewBag.UltimoInicio =
                usuario?.ULTIMO_INICIO_SESION?.ToString("dd/MM/yyyy") ?? "Nunca";

            return View("Edit", formulario);
        }

        private void ValidarRolYEstado(EditarUsuarioViewModel formulario)
        {
            if (formulario.RolId.HasValue &&
                _rolManager.GetRolFromID(formulario.RolId.Value) == null)
            {
                ModelState.AddModelError("RolId", "El rol seleccionado ya no existe.");
            }

            if (formulario.EstadoId.HasValue &&
                _statusManager.GetEstadoFromID(formulario.EstadoId.Value) == null)
            {
                ModelState.AddModelError("EstadoId", "El estado seleccionado ya no existe.");
            }
        }

        private static void AplicarDatos(
            STP_USUARIO usuario, EditarUsuarioViewModel formulario)
        {
            usuario.NOMBRE = formulario.Nombre.Trim();
            usuario.PRIMER_APELLIDO = formulario.PrimerApellido.Trim();
            usuario.SEGUNDO_APELLIDO = formulario.SegundoApellido.Trim();
            usuario.CORREO = formulario.Correo.Trim().ToLowerInvariant();
            usuario.ROL_ID = formulario.RolId.Value;
            usuario.ESTADO_ID = formulario.EstadoId.Value;
        }

        private static bool EsErrorSql(DbUpdateException ex, params int[] numeros)
        {
            var errorSql = ex.GetBaseException() as SqlException;
            return errorSql != null && numeros.Contains(errorSql.Number);
        }
    }
}
using System;
using System.Linq;
using System.Web.Mvc;
using MVC.Models;
using STP.DataAccess;
using STP.Services;

namespace MVC.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketManager _ticketManager = new TicketManager();
        private readonly StatusManager _statusManager = new StatusManager();

        public ActionResult Index()
        {
            return View(_ticketManager.GetAllTicketsFromDataModel());
        }

        [Administrador]
        public ActionResult Administrar()
        {
            return View(_ticketManager.GetAllTicketsFromDataModel());
        }

        [Administrador]
        [HttpGet]
        public ActionResult Crear()
        {
            return MostrarFormulario(new CrearTiqueteViewModel());
        }

        [Administrador]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(CrearTiqueteViewModel modelo)
        {
            ValidarTiquete(modelo);

            if (!ModelState.IsValid)
            {
                return MostrarFormulario(modelo);
            }

            var tiquete = new STP_TICKET
            {
                REGISTRATION_DATE = DateTime.Today,
                USUARIO_ID = int.Parse(User.Identity.Name)
            };

            AplicarDatos(tiquete, modelo);
            _ticketManager.Add(tiquete);

            TempData["MensajeTiquete"] = "El tiquete se creó correctamente.";
            return RedirectToAction("Administrar");
        }

        [Administrador]
        [HttpGet]
        public ActionResult Editar(int id)
        {
            var tiquete = _ticketManager.GetTicketFromID(id);
            if (tiquete == null)
            {
                return HttpNotFound();
            }

            var modelo = new CrearTiqueteViewModel
            {
                NombreEvento = tiquete.EVENT_NAME,
                TipoTiquete = tiquete.TICKET_TYPE,
                Precio = tiquete.PRICE,
                FechaEvento = tiquete.EVENT_DATE,
                EstadoId = tiquete.ESTADO_ID
            };

            return MostrarFormulario(modelo, id);
        }

        [Administrador]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(int id, CrearTiqueteViewModel modelo)
        {
            var tiquete = _ticketManager.GetTicketFromID(id);
            if (tiquete == null)
            {
                return HttpNotFound();
            }

            ValidarTiquete(modelo);

            if (!ModelState.IsValid)
            {
                return MostrarFormulario(modelo, id);
            }

            AplicarDatos(tiquete, modelo);
            tiquete.MODIFICATION_DATE = DateTime.Today;
            _ticketManager.Update(tiquete);

            TempData["MensajeTiquete"] = "El tiquete se actualizó correctamente.";
            return RedirectToAction("Administrar");
        }

        [Administrador]
        [HttpGet]
        public ActionResult Detalle(int id)
        {
            var tiquete = _ticketManager.GetTicketFromID(id);
            if (tiquete == null)
            {
                return HttpNotFound();
            }

            return View(tiquete);
        }

        [Administrador]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int id)
        {
            if (_ticketManager.GetTicketFromID(id) == null)
            {
                return HttpNotFound();
            }

            _ticketManager.Delete(id);

            TempData["MensajeTiquete"] = "El tiquete se eliminó correctamente.";
            return RedirectToAction("Administrar");
        }

        [HttpGet]
        public ActionResult Comprar(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index");
            }

            var referencia = _ticketManager.GetTicketFromID(id.Value);

            if (referencia == null ||
                referencia.STP_ESTADO?.NOMBRE_ESTADO == "Inactivo")
            {
                return HttpNotFound();
            }

            var tiquetes = _ticketManager.GetAllTicketsFromDataModel()
                .Where(t => t.EVENT_NAME == referencia.EVENT_NAME &&
                            t.STP_ESTADO?.NOMBRE_ESTADO != "Inactivo")
                .OrderBy(t => t.EVENT_DATE)
                .ThenBy(t => t.PRICE)
                .ToList();

            ViewBag.NombreEvento = referencia.EVENT_NAME;
            return View(tiquetes);
        }

        private ViewResult MostrarFormulario(
            CrearTiqueteViewModel modelo, int? id = null)
        {
            ViewBag.TiqueteId = id;
            ViewBag.Estados = new SelectList(
                _statusManager.GetAllEstadosFromDataModel(),
                "ESTADO_ID", "NOMBRE_ESTADO", modelo.EstadoId);

            return View("Crear", modelo);
        }

        private void ValidarTiquete(CrearTiqueteViewModel modelo)
        {
            if (modelo.EstadoId.HasValue &&
                _statusManager.GetEstadoFromID(modelo.EstadoId.Value) == null)
            {
                ModelState.AddModelError(
                    "EstadoId", "El estado seleccionado ya no existe.");
            }

            if (modelo.Precio.HasValue)
            {
                decimal precio = modelo.Precio.Value;

                if (precio < 0m || precio > 9999999999.99m)
                {
                    ModelState.AddModelError("Precio", "Ingresá un precio válido.");
                }
                else if (decimal.Round(precio, 2) != precio)
                {
                    ModelState.AddModelError(
                        "Precio", "Usá como máximo dos decimales.");
                }
            }
        }

        private static void AplicarDatos(
            STP_TICKET tiquete, CrearTiqueteViewModel modelo)
        {
            tiquete.EVENT_NAME = modelo.NombreEvento.Trim();
            tiquete.TICKET_TYPE = modelo.TipoTiquete.Trim();
            tiquete.PRICE = modelo.Precio.Value;
            tiquete.EVENT_DATE = modelo.FechaEvento.Value.Date;
            tiquete.ESTADO_ID = modelo.EstadoId.Value;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using STP.Services;

namespace MVC.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketManager _ticketManager;

        public TicketController()
        {
            _ticketManager = new TicketManager();
        }

        // GET: Ticket  -> catálogo de eventos para los usuarios (lee de la base de datos)
        public ActionResult Index()
        {
            var tiquetes = _ticketManager.GetAllTicketsFromDataModel();
            return View(tiquetes);
        }

        // GET: Ticket/Administrar  -> listado para administradores (lee de la base de datos)
        public ActionResult Administrar()
        {
            var tiquetes = _ticketManager.GetAllTicketsFromDataModel();
            return View(tiquetes);
        }

        // GET: Ticket/Comprar/1  -> maqueta (aún sin back-end)
        public ActionResult Comprar(int? id)
        {
            ViewBag.EventoId = id ?? 1;
            return View();
        }

        // GET: Ticket/Crear  -> maqueta (aún sin back-end)
        public ActionResult Crear()
        {
            return View();
        }
    }
}

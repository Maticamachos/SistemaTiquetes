using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using STP.Services;

namespace MVC.Controllers
{
    [Administrador]
    public class UserController : Controller
    {
        private readonly UserManager _userManager;

        public UserController()
        {
            _userManager = new UserManager();
        }

        // GET: User
        public ActionResult Index()
        {
            var usuarios = _userManager.GetAllUsuariosFromDataModel();
            return View(usuarios);
        }
    }
}

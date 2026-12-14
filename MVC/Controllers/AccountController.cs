using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using MVC.Models;
using STP.DataAccess;

namespace MVC.Controllers
{
    public class AccountController : Controller
    {
        private const int IteracionesHash = 600000;

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string correo, string contrasena, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Correo = correo;

            if (string.IsNullOrWhiteSpace(correo) ||
                correo.Trim().Length > 100 ||
                string.IsNullOrEmpty(contrasena) ||
                contrasena.Length > 256)
            {
                ModelState.AddModelError("", "Revisá el correo y la contraseña.");
                return View();
            }

            using (var db = new PAP_TICKETSG8Entities())
            {
                var usuarios = db.Database.SqlQuery<Credencial>(
                    @"SELECT TOP (2)
                          u.USUARIO_ID AS Id,
                          u.PASSWORD_HASH AS PasswordHash
                      FROM dbo.STP_USUARIO AS u
                      INNER JOIN dbo.STP_ESTADO AS e ON e.ESTADO_ID = u.ESTADO_ID
                      WHERE u.CORREO = @correo
                        AND e.NOMBRE_ESTADO = 'Activo'",
                    new SqlParameter("@correo", SqlDbType.VarChar, 100)
                    {
                        Value = correo.Trim()
                    }).ToList();

                if (usuarios.Count != 1 ||
                    !VerificarContrasena(contrasena, usuarios[0].PasswordHash))
                {
                    ModelState.AddModelError("", "El correo o la contraseña no son válidos.");
                    return View();
                }

                int usuarioId = usuarios[0].Id;

                db.Database.ExecuteSqlCommand(
                    @"UPDATE dbo.STP_USUARIO
                      SET ULTIMO_INICIO_SESION = CONVERT(date, GETDATE())
                      WHERE USUARIO_ID = @id",
                    new SqlParameter("@id", SqlDbType.Int) { Value = usuarioId });

                FormsAuthentication.SetAuthCookie(usuarioId.ToString(), false);
            }

            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Ticket");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Ticket");
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult Register()
        {
            return View(new RegistroViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string correo = modelo.Correo.Trim().ToLowerInvariant();

            using (var db = new PAP_TICKETSG8Entities())
            {
                int correoExistente = db.Database.SqlQuery<int>(
                    "SELECT COUNT(*) FROM dbo.STP_USUARIO WHERE CORREO = @correo",
                    new SqlParameter("@correo", SqlDbType.VarChar, 100)
                    {
                        Value = correo
                    }).Single();

                if (correoExistente > 0)
                {
                    ModelState.AddModelError("Correo", "Ya existe una cuenta con ese correo.");
                    return View(modelo);
                }

                string hash = GenerarHash(modelo.Contrasena);

                try
                {
                    int filas = db.Database.ExecuteSqlCommand(
                        @"INSERT INTO dbo.STP_USUARIO
                            (NOMBRE, PRIMER_APELLIDO, SEGUNDO_APELLIDO, CORREO,
                             ESTADO_ID, ROL_ID, PASSWORD_HASH)
                          SELECT @nombre, @primerApellido, @segundoApellido, @correo,
                                 estado.ESTADO_ID, rol.ROL_ID, @hash
                          FROM (
                              SELECT TOP (1) ESTADO_ID
                              FROM dbo.STP_ESTADO
                              WHERE NOMBRE_ESTADO = 'Activo'
                              ORDER BY ESTADO_ID
                          ) AS estado
                          CROSS JOIN (
                              SELECT TOP (1) ROL_ID
                              FROM dbo.STP_ROL
                              WHERE NOMBRE = 'Cliente'
                              ORDER BY ROL_ID
                          ) AS rol",
                        new SqlParameter("@nombre", SqlDbType.VarChar, 100)
                        {
                            Value = modelo.Nombre.Trim()
                        },
                        new SqlParameter("@primerApellido", SqlDbType.VarChar, 100)
                        {
                            Value = modelo.PrimerApellido.Trim()
                        },
                        new SqlParameter("@segundoApellido", SqlDbType.VarChar, 100)
                        {
                            Value = modelo.SegundoApellido.Trim()
                        },
                        new SqlParameter("@correo", SqlDbType.VarChar, 100)
                        {
                            Value = correo
                        },
                        new SqlParameter("@hash", SqlDbType.VarChar, 200)
                        {
                            Value = hash
                        });

                    if (filas == 0)
                    {
                        ModelState.AddModelError(
                            "", "El registro no está disponible en este momento.");
                        return View(modelo);
                    }
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    ModelState.AddModelError("Correo", "Ya existe una cuenta con ese correo.");
                    return View(modelo);
                }
            }

            TempData["CuentaCreada"] = "Tu cuenta se creó correctamente. Ya podés iniciar sesión.";
            return RedirectToAction("Login");
        }

        [Authorize]
        [HttpGet]
        public ActionResult Perfil()
        {
            using (var db = new PAP_TICKETSG8Entities())
            {
                var usuario = BuscarUsuarioActivoDeSesion(db);

                if (usuario == null)
                {
                    return new HttpStatusCodeResult(403, "Acceso denegado");
                }

                return View(new PerfilViewModel
                {
                    Nombre = usuario.NOMBRE,
                    PrimerApellido = usuario.PRIMER_APELLIDO,
                    SegundoApellido = usuario.SEGUNDO_APELLIDO,
                    Correo = usuario.CORREO
                });
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Perfil(
            [Bind(Include = "Nombre,PrimerApellido,SegundoApellido")] PerfilViewModel modelo)
        {
            using (var db = new PAP_TICKETSG8Entities())
            {
                var usuario = BuscarUsuarioActivoDeSesion(db);

                if (usuario == null)
                {
                    return new HttpStatusCodeResult(403, "Acceso denegado");
                }

                if (!ModelState.IsValid)
                {
                    modelo.Correo = usuario.CORREO;
                    return View(modelo);
                }

                usuario.NOMBRE = modelo.Nombre.Trim();
                usuario.PRIMER_APELLIDO = modelo.PrimerApellido.Trim();
                usuario.SEGUNDO_APELLIDO = modelo.SegundoApellido.Trim();

                db.SaveChanges();
            }

            TempData["MensajePerfil"] = "Tu perfil se actualizó correctamente.";
            return RedirectToAction("Perfil");
        }

        private STP_USUARIO BuscarUsuarioActivoDeSesion(PAP_TICKETSG8Entities db)
        {
            if (!int.TryParse(User.Identity.Name, out int usuarioId))
            {
                return null;
            }

            return db.Set<STP_USUARIO>().SingleOrDefault(usuario =>
                usuario.USUARIO_ID == usuarioId &&
                usuario.STP_ESTADO.NOMBRE_ESTADO == "Activo");
        }

        private static string GenerarHash(string contrasena)
        {
            byte[] salt = new byte[16];

            using (var generador = RandomNumberGenerator.Create())
            {
                generador.GetBytes(salt);
            }

            using (var derivador = new Rfc2898DeriveBytes(
                contrasena, salt, IteracionesHash, HashAlgorithmName.SHA256))
            {
                byte[] hash = derivador.GetBytes(32);
                return IteracionesHash + "|" + Convert.ToBase64String(salt) +
                       "|" + Convert.ToBase64String(hash);
            }
        }

        private static bool VerificarContrasena(string contrasena, string almacenado)
        {
            if (string.IsNullOrWhiteSpace(almacenado))
            {
                return false;
            }

            string[] partes = almacenado.Split('|');

            if (partes.Length != 3 || partes[0] != IteracionesHash.ToString())
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(partes[1]);
                byte[] esperado = Convert.FromBase64String(partes[2]);

                if (salt.Length != 16 || esperado.Length != 32)
                {
                    return false;
                }

                using (var derivador = new Rfc2898DeriveBytes(
                    contrasena, salt, IteracionesHash, HashAlgorithmName.SHA256))
                {
                    byte[] calculado = derivador.GetBytes(32);
                    int diferencia = 0;

                    for (int i = 0; i < esperado.Length; i++)
                    {
                        diferencia |= esperado[i] ^ calculado[i];
                    }

                    return diferencia == 0;
                }
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public sealed class Credencial
        {
            public int Id { get; set; }
            public string PasswordHash { get; set; }
        }
    }

    public sealed class AdministradorAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            return base.AuthorizeCore(httpContext) && EsAdministrador(httpContext);
        }

        public static bool EsAdministrador(HttpContextBase httpContext)
        {
            var identidad = httpContext.User?.Identity;

            if (identidad == null ||
                !identidad.IsAuthenticated ||
                !int.TryParse(identidad.Name, out int usuarioId))
            {
                return false;
            }

            using (var db = new PAP_TICKETSG8Entities())
            {
                return db.Database.SqlQuery<int>(
                    @"SELECT COUNT(*)
                      FROM dbo.STP_USUARIO AS u
                      INNER JOIN dbo.STP_ROL AS r ON r.ROL_ID = u.ROL_ID
                      INNER JOIN dbo.STP_ESTADO AS e ON e.ESTADO_ID = u.ESTADO_ID
                      WHERE u.USUARIO_ID = @id
                        AND r.NOMBRE = 'Administrador'
                        AND e.NOMBRE_ESTADO = 'Activo'",
                    new SqlParameter("@id", SqlDbType.Int) { Value = usuarioId }
                ).Single() == 1;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext context)
        {
            if (context.HttpContext.User.Identity.IsAuthenticated)
            {
                context.Result = new HttpStatusCodeResult(403, "Acceso denegado");
                return;
            }

            base.HandleUnauthorizedRequest(context);
        }
    }
}
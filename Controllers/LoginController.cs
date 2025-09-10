using login_prueba1.Models;
using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace login_prueba1.Controllers
{
    public class LoginController : Controller
    {
        private UsuarioRepository db = new UsuarioRepository();
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string correo, string passwordd)
        {
            var correoParam = new SqlParameter("@correo", correo);
            var passwordParam = new SqlParameter("@passwordd", passwordd);

            var user = db.Database.SqlQuery<Usuario>(
                "sp_Usuario_Login @correo, @passwordd", correoParam, passwordParam
            ).FirstOrDefault();

            if (user != null)
            {
                Session["Usuario"] = user.Nombres.Trim();
                return RedirectToAction("Bienvenido");
            }

            ViewBag.Mensaje = "Correo o contraseña incorrectos.";
            return View();
        }

        public ActionResult Bienvenido()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index");

            ViewBag.NombreUsuario = Session["Usuario"];
            return View();
        }

        public ActionResult CerrarSesion()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }

        public ActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Registrar(string nombres, string correo, string passwordd)
        {
            var existeUsuario = db.Database.SqlQuery<Usuario>(
                "SELECT * FROM Usuario WHERE Correo = @correo",
                new SqlParameter("@correo", correo)
            ).FirstOrDefault();

            if (existeUsuario != null)
            {
                ViewBag.Mensaje = "Correo ya en uso.";
                return View();
            }

            var parametros = new[]
            {
                new SqlParameter("@nombres", nombres),
                new SqlParameter("@correo", correo),
                new SqlParameter("@passwordd", passwordd)
            };

            db.Database.ExecuteSqlCommand("sp_Usuario_Insert @nombres, @correo, @passwordd", parametros);

            TempData["RegistroExitoso"] = "Usuario registrado correctamente";
            return RedirectToAction("Index");
        }

        public ActionResult Editar()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Index");

            string nombre = Session["Usuario"].ToString();

            var usuario = db.Database.SqlQuery<Usuario>(
                "SELECT * FROM Usuario WHERE Nombres = @nombres",
                new SqlParameter("@nombres", nombre)
            ).FirstOrDefault();

            return View(usuario);
        }

        [HttpPost]
        public ActionResult Editar(int id, string nombres, string passwordd)
        {
            var usuario = db.Usuarios.Find(id);

            if (usuario != null)
            {
                var parametros = new[]
                {
                    new SqlParameter("@correo", usuario.Correo),
                    new SqlParameter("@passwordd", passwordd)
                };

                db.Database.ExecuteSqlCommand("sp_Usuario_Update @correo, @passwordd", parametros);

                usuario.Nombres = nombres;
                usuario.Update_At = DateTime.Now;
                db.SaveChanges();

                Session["Usuario"] = nombres;
                TempData["MensajeActualizado"] = "Se ha actualizado correctamente";
                return RedirectToAction("Bienvenido");
            }

            return View();
        }

    }
}

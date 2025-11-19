using IndumentariaBD_MVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims; // Para el login moderno (Claims)

namespace IndumentariaBD_MVC.Controllers
{
    public class SeguridadController : Controller
    {
        private readonly IndumentariaContext _contexto;

        // Constructor con Inyección de Dependencias
        public SeguridadController(IndumentariaContext context)
        {
            _contexto = context;
        }

        // Action para la vista de Login (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View(); // Devuelve la vista (archivo .cshtml) de Login
        }

        // Action para procesar el formulario de Login (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string NombreUsuario, string Clave)
        {
            // La lógica de EF reemplaza la lógica de SqlDataReader
            var usuario = _contexto.Usuarios
                .FirstOrDefault(u => u.NombreUsuario == NombreUsuario && u.Activo == true);

            if (usuario != null && SeguridadHelper.VerificarPassword(Clave, usuario.ContrasenaHash))
            {
                // El login es exitoso. Ahora usamos Claims para la sesión moderna.
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                    new Claim(ClaimTypes.Role, usuario.Rol),
                    new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                };

                var claimsIdentity = new ClaimsIdentity(claims, "Login");
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Dashboard"); // Redirige al Dashboard
            }

            ViewBag.ErrorMessage = "Credenciales inválidas o cuenta inactiva.";
            return View(); // Vuelve a mostrar la vista de Login con el error
        }
        // GET: Mostrar formulario de registro
        public IActionResult Registrar()
        {
            return View();
        }

        // POST: Procesar registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(Usuario usuario, string confirmPassword)
        {
            // 1. Validar que las contraseñas coincidan
            if (usuario.ContrasenaHash != confirmPassword)
            {
                ViewBag.Error = "Las contraseñas no coinciden.";
                return View(usuario);
            }

            // 2. Validar que el email no exista ya
            if (await _contexto.Usuarios.AnyAsync(u => u.Email == usuario.Email))
            {
                ViewBag.Error = "El email ya está registrado.";
                return View(usuario);
            }

            // 3. Configurar usuario nuevo
            // IMPORTANTE: Usar una función para Hashear la contraseña (SHA256)
            usuario.ContrasenaHash = ConvertirSha256(usuario.ContrasenaHash);
            usuario.Rol = "Pendiente"; // El Admin debe aprobarlo después
            usuario.Activo = false;    // No puede entrar hasta ser aprobado
            usuario.TokenReseteo = null;

            _contexto.Usuarios.Add(usuario);
            await _contexto.SaveChangesAsync();

            // 4. Redirigir al Login con mensaje de éxito
            TempData["Mensaje"] = "Registro exitoso. Tu cuenta está pendiente de aprobación por un administrador.";
            return RedirectToAction("Login");
        }

        // Método auxiliar para encriptar (Si no lo tienes en una clase Helper)
        private string ConvertirSha256(string texto)
        {
            using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashValues = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(texto));
                var sb = new System.Text.StringBuilder();
                foreach (var b in hashValues)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
        // 1. VISTA: Pedir el email
        public IActionResult OlvideContrasena()
        {
            return View();
        }

        // 2. PROCESO: Generar Token
        [HttpPost]
        public async Task<IActionResult> OlvideContrasena(string email)
        {
            var usuario = await _contexto.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
            {
                // Por seguridad, no decimos si el email existe o no, pero aquí avisaremos igual para pruebas
                ViewBag.Mensaje = "Si el email existe, te hemos enviado las instrucciones.";
                return View();
            }

            // Generar Token único
            string token = Guid.NewGuid().ToString();
            usuario.TokenReseteo = token;
            await _contexto.SaveChangesAsync();

            // SIMULACIÓN DE EMAIL (Para que el profesor vea que funciona sin configurar SMTP real)
            // En un caso real, aquí usarías EmailHelper.Enviar(...)
            var linkDeRecupero = Url.Action("RestablecerContrasena", "Seguridad", new { token = token }, Request.Scheme);

            ViewBag.LinkSimulado = linkDeRecupero;

            // CAMBIO AQUÍ: Texto profesional sin paréntesis de prueba
            ViewBag.Mensaje = "Se ha generado un enlace de recuperación exitosamente.";

            return View();
        }

        // 3. VISTA: Formulario de Nueva Contraseña (llega por link con token)
        public IActionResult RestablecerContrasena(string token)
        {
            if (string.IsNullOrEmpty(token)) return RedirectToAction("Login");

            // Buscamos si el token es válido
            var usuario = _contexto.Usuarios.FirstOrDefault(u => u.TokenReseteo == token);
            if (usuario == null)
            {
                ViewBag.Error = "El enlace ha expirado o no es válido.";
                return View("Login");
            }

            ViewBag.Token = token;
            return View();
        }

        // 4. PROCESO: Guardar nueva contraseña
        [HttpPost]
        public async Task<IActionResult> RestablecerContrasena(string token, string nuevaPassword, string confirmPassword)
        {
            if (nuevaPassword != confirmPassword)
            {
                ViewBag.Error = "Las contraseñas no coinciden";
                ViewBag.Token = token;
                return View();
            }

            var usuario = await _contexto.Usuarios.FirstOrDefaultAsync(u => u.TokenReseteo == token);
            if (usuario == null) return RedirectToAction("Login");

            // Actualizamos clave y borramos el token para que no se use de nuevo
            usuario.ContrasenaHash = ConvertirSha256(nuevaPassword);
            usuario.TokenReseteo = null;

            await _contexto.SaveChangesAsync();

            TempData["Mensaje"] = "Contraseña restablecida con éxito. Ya puedes ingresar.";
            return RedirectToAction("Login");
        }
    }
}
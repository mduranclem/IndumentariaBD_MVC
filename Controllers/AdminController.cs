using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using IndumentariaBD_MVC.Models;
using System.Threading.Tasks;
using System.Linq;

namespace IndumentariaBD_MVC.Controllers
{
    [Authorize(Roles = "Admin")] // ¡Solo el Admin puede entrar aquí!
    public class AdminController : Controller
    {
        private readonly IndumentariaContext _contexto;

        public AdminController(IndumentariaContext context)
        {
            _contexto = context;
        }

        // ---------------------------------------------------------
        // 1. VISTAS
        // ---------------------------------------------------------

        // GET: /Admin/Aprobaciones
        // Esta es la acción principal que carga tu vista Aprobaciones.cshtml
        public async Task<IActionResult> Aprobaciones()
        {
            var usuarios = await _contexto.Usuarios.ToListAsync();
            return View(usuarios);
        }

        // GET: /Admin/Index
        // (Opcional) Si alguien entra a /Admin sin especificar, lo mandamos a Aprobaciones
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Aprobaciones));
        }

        // ---------------------------------------------------------
        // 2. ACCIONES (POST)
        // ---------------------------------------------------------

        // Acción: APROBAR (Antes: AprobarUsuario)
        // Cambiamos el nombre a "Aprobar" para que coincida con el formulario de la vista
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprobar(int id, string rolAsignado)
        {
            var usuario = await _contexto.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            usuario.Activo = true;
            usuario.Rol = rolAsignado; // Ej: "Vendedor" o "Admin"

            // SEGURIDAD: Limpiamos token de reseteo al activar para evitar usos viejos
            usuario.TokenReseteo = null;

            await _contexto.SaveChangesAsync();

            TempData["Mensaje"] = $"Usuario {usuario.NombreUsuario} aprobado como {rolAsignado}.";
            return RedirectToAction(nameof(Aprobaciones));
        }

        // Acción: RECHAZAR (Antes: RechazarUsuario)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rechazar(int id)
        {
            var usuario = await _contexto.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            _contexto.Usuarios.Remove(usuario); // Lo borramos físicamente
            await _contexto.SaveChangesAsync();

            TempData["Error"] = "Solicitud rechazada y usuario eliminado.";
            return RedirectToAction(nameof(Aprobaciones));
        }

        // Acción: DESACTIVAR (Antes: DesactivarUsuario)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(int id)
        {
            var usuario = await _contexto.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            usuario.Activo = false; // Solo quitamos el acceso

            await _contexto.SaveChangesAsync();
            TempData["Mensaje"] = $"Acceso revocado para {usuario.NombreUsuario}.";
            return RedirectToAction(nameof(Aprobaciones));
        }
    }
}
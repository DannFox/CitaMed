using CitMed.Data;
using CitMed.Helpers;
using CitMed.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CitMed.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: /Auth/Login
        public IActionResult Login(string? returnUrl = null)
        {
            var model = new LoginViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
           if (!ModelState.IsValid)
           {
                return View(model);
            }

           var empleado = await _context.Empleados
                .Include(e => e.Credencial)
                .FirstOrDefaultAsync(e => e.Correo == model.Correo && e.Estado == Models.Empleado.EstadoEmpleado.Activo );
            if (empleado == null || empleado.Credencial == null)
            {
                TempData["ErrorMessage"] = "Usuario o contraseña incorrectos";
                return View(model);
            }

            //Verifica si usuario está bloqueado
            if (empleado.Credencial.EstaBloqueado)
            {
                TempData["ErrorMessage"] = "La cuenta está bloqueada. Contacte al administrador.";
                return View(model);
            }

            // Verifica la contraseña
            bool passwordValid = PasswordHelper.VerifyPassword(
                model.Password,
                empleado.Credencial.PasswordHash,
                empleado.Credencial.PasswordSalt);

            if (!passwordValid)
            {
                empleado.Credencial.IntentosFallidos++;
                if (empleado.Credencial.IntentosFallidos >= 5)
                {
                    empleado.Credencial.BloqueadoHasta = DateTime.Now.AddMinutes(15);
                    TempData["ErrorMessage"] = "La cuenta ha sido bloqueada por múltiples intentos fallidos";
                }
                else
                {
                    TempData["ErrorMessage"] = "Usuario o contraseña incorrectos";
                }

                await _context.SaveChangesAsync();
                return View(model);
            }

            //Resetear intentos fallidos
            empleado.Credencial.IntentosFallidos = 0;
            empleado.Credencial.BloqueadoHasta = null;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Inicio de sesión exitoso. ¡Bienvenido!";
            
            return RedirectToAction("Dashboard", "Home");

        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            // TODO: Lógica de logout
            TempData["InfoMessage"] = "Sesión cerrada correctamente.";
            return RedirectToAction("Login");
        }
    }
}

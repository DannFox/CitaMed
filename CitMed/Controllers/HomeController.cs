using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using CitMed.Data;
using CitMed.Models;
using CitMed.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CitMed.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // Redirigir al login si no está autenticado
            return RedirectToAction("Login", "Auth");
        }

        // ← AGREGAR ESTE MÉTODO ↓
        public async Task<IActionResult> Dashboard()
        {

            var model = new DashboardViewModel
            { 
                CitasHoy = await _context.Citas.CountAsync(c => c.Fecha.Date == DateTime.Today),
                CitasPendientes = await _context.Citas.CountAsync(c => c.Estado == "Pendiente"),
                PacientesActivos = await _context.Pacientes.CountAsync(p => p.Estado),
                MedicosActivos = await _context.Empleados.CountAsync(e => e.Estado == CitMed.Models.Empleado.EstadoEmpleado.Activo && e.EspecialidadId != null)
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

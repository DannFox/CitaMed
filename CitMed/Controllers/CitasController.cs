using CitMed.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitMed.Controllers
{
    public class CitasController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CitasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Citas
        public async Task<IActionResult> Index()
        {
            var citas = await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Empleado)
                .ToListAsync();
            return View(citas);
        }

        // Puedes agregar aquí las acciones Create, Edit, Details, Delete según lo necesites
    }
}

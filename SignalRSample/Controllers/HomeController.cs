using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRLab01.Data;
using SignalRLab01.Hubs;
using SignalRLab01.Models;
using System.Diagnostics;

namespace SignalRLab01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHubContext<DepartmentHub> _departmentHub;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger,
            IHubContext<DepartmentHub> departmentHub,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
            _departmentHub = departmentHub;
        }

        public IActionResult Index()
        {
            return RedirectToAction(nameof(DisplayDepartment));
        }

        public IActionResult DisplayDepartment()
        {
            return View();
        }

        public IActionResult AddDepartment()
        {
            return View(new Department());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDepartment(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(department);
                await _context.SaveChangesAsync();
                await _departmentHub.Clients.All.SendAsync("newDepartment");
                return RedirectToAction(nameof(DisplayDepartment));
            }
            return View(department);
        }

        [HttpGet]
        public IActionResult GetAllDepartments()
        {
            var departmentList = _context.Departments.ToList();
            return Json(new { data = departmentList });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
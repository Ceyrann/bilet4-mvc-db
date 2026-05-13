using System.Diagnostics;
using Bilet4_Mvc.DAL;
using Bilet4_Mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet4_Mvc.Controllers
{
    public class HomeController : Controller
    {
        private TeamDbContext _context { get; }

        public HomeController(TeamDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Team> DewiTeams = _context.DewiTeam.ToList();
            return View(DewiTeams);
        }

       

    }
}

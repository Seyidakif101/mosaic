using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_5.Context;
using Simulation_5.ViewModels.PersonViewModels;
using System.Diagnostics;

namespace Simulation_5.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        
        public async Task<IActionResult> IndexAsync()
        {
            var people = await _context.People.Select(x => new PersonGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description=x.Description,
                ImagePath = x.ImagePath,
                IsiName = x.Isi.Name
            }).ToListAsync();

            return View(people);

        }
    }
}

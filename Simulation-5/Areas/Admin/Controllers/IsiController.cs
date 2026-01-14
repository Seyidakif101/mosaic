using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_5.Context;
using Simulation_5.Models;
using Simulation_5.ViewModels.IsiViewModels;

namespace Simulation_5.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class IsiController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var isis = await _context.Isis.Select(x => new IsiGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(isis);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();

        }
        [HttpPost]

        public async Task<IActionResult> Create(IsiCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            Isi isi = new()
            {
                Name = vm.Name

            };
            await _context.Isis.AddAsync(isi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var isi = await _context.Isis.FindAsync(id);
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            IsiUpdateVM vm = new()
            {
                Id = isi.Id,
                Name = isi.Name
            };
            return View(vm);

        }
        [HttpPost]
        public async Task<IActionResult> Update(IsiUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            var existIsi = await _context.Isis.FindAsync(vm.Id);
            if (existIsi is null)
            {
                return BadRequest();
            }
            existIsi.Name = vm.Name;
            _context.Isis.Update(existIsi);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delet(int id)
        {

            var isi = await _context.Isis.FindAsync(id);

            if (isi is null)
                return NotFound();

            _context.Isis.Remove(isi);
            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));

        }
    }
}

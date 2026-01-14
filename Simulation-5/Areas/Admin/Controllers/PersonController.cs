using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.DependencyResolver;
using Simulation_5.Context;
using Simulation_5.Helper;
using Simulation_5.Models;
using Simulation_5.ViewModels.IsiViewModels;
using Simulation_5.ViewModels.PersonViewModels;

namespace Simulation_5.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PersonController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;
        public PersonController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "images");
        }
        public async Task<IActionResult> Index()
        {
            var people = await _context.People.Select(x => new PersonGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description=x.Description,
                ImagePath=x.ImagePath,
                IsiName=x.Isi.Name
            }).ToListAsync();
            return View(people);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await _sendIsiWithViewBag();
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Create(PersonCreateVM vm)
        {
            await _sendIsiWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var exsitIsi = await _context.Isis.AnyAsync(x => x.Id == vm.IsiId);
            if (!exsitIsi)
            {
                ModelState.AddModelError("IsiId", "Bele Is yoxdur.");
                return View(vm);
            }
            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "olcu 2mb boyukdue");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "Image tipinden daxil ele");
                return View(vm);
            }
            string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
            Person person = new()
            {
                Name = vm.Name,
                Description=vm.Description,
                ImagePath= uniqueFileName,
                IsiId=vm.IsiId
            };
            await _context.People.AddAsync(person);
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
        public async Task<IActionResult> Update(PersonUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            var exsitIsi = await _context.Isis.AnyAsync(x => x.Id == vm.IsiId);
            if (!exsitIsi)
            {
                ModelState.AddModelError("IsiId", "Bele Is yoxdur.");
                return View(vm);
            }
            if (!vm.Image?.CheckSize(2)??false)
            {
                ModelState.AddModelError("Image", "olcu 2mb boyukdue");
                return View(vm);
            }
            if (!vm.Image?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("Image", "Image tipinden daxil ele");
                return View(vm);
            }
            var existPerson = await _context.People.FindAsync(vm.Id);
            if (existPerson is null)
            {
                return BadRequest();
            }
            existPerson.Name = vm.Name;
            existPerson.Description = vm.Description;
            if (vm.Image is { })
            {
                string newImagePath = await vm.Image.FileUploadAsync(_folderPath);

                string oldImagePath = Path.Combine(_folderPath, existPerson.ImagePath);
                FileHelper.FileDelete(oldImagePath);

                existPerson.ImagePath = newImagePath;
            }
            _context.People.Update(existPerson);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delet(int id)
        {

            var person = await _context.People.FindAsync(id);

            if (person is null)
                return NotFound();

            _context.People.Remove(person);
            await _context.SaveChangesAsync();
            string deletedImagePath = Path.Combine(_folderPath, person.ImagePath);

            FileHelper.FileDelete(deletedImagePath);


            return RedirectToAction(nameof(Index));

        }

        private async Task _sendIsiWithViewBag()
        {
            var isis = await _context.Isis.Select(c => new SelectListItem()
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToListAsync();

            ViewBag.Isis = isis;
        }


    }
}

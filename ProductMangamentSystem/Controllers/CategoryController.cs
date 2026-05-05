using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductMangamentSystem.Models;
using ProductMangamentSystem.ViewModels;
using Student_Management_System.Data;

namespace ProductMangamentSystem.Controllers
{
    

    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Load page
        public async Task<IActionResult> Index()
        {
            var vm = new CategoryVM
            {
                CategoryList = await _context.Categories.ToListAsync()
            };

            return View(vm);
        }

        // POST: Create category
        [HttpPost]
        public async Task<IActionResult> Create(CategoryVM vm)
        {
            if (ModelState.IsValid)
            {
                if (vm.Id == 0)
                {
                    // CREATE
                    var category = new Category
                    {
                        Name = vm.Name,
                        IsActive = vm.IsActive
                    };

                    _context.Categories.Add(category);
                }
                else
                {
                    // UPDATE
                    var data = await _context.Categories.FindAsync(vm.Id);

                    if (data != null)
                    {
                        data.Name = vm.Name;
                        data.IsActive = vm.IsActive;
                    }
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Category");
        }

        // GET:  Edit
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _context.Categories.FindAsync(id);

            if (data == null)
                return NotFound();

            var vm = new CategoryVM
            {
                Id = data.Id,
                Name = data.Name,
                IsActive = data.IsActive
            };

            return View(vm);
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(CategoryVM vm)
        {
            if (ModelState.IsValid)
            {
                var data = await _context.Categories.FindAsync(vm.Id);

                if (data == null)
                    return NotFound();

                data.Name = vm.Name;
                data.IsActive = vm.IsActive;

                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Category");
            }

            return View(vm);
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Categories.FindAsync(id);

            if (data != null)
            {
                _context.Categories.Remove(data);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Category");
        }
    
        // Here the sub
    }
}

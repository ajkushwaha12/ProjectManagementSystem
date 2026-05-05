using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductMangamentSystem.Models;
using ProductMangamentSystem.ViewModels;
using Student_Management_System.Data;

namespace ProductMangamentSystem.Controllers
{


    public class SubCategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubCategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Load page
        public async Task<IActionResult> Index()
        {
            var vm = new SubCategoryVM
            {
                Categories = await _context.Categories.ToListAsync(),
                SubCategoryList = await _context.SubCategories
                    .Include(x => x.CategorySubCategories)
                    .ThenInclude(x => x.Category)
                    .ToListAsync()
            };

            return View(vm);
        }


        // POST: Create and update subcategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubCategoryVM vm)
        {
            if (!ModelState.IsValid)
            {
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    foreach (var err in errors)
                    {
                        Console.WriteLine($"{key} -> {err.ErrorMessage}");
                    }
                }

                return RedirectToAction("Index");
            }

            SubCategory subCategory;

            // 👉 UPDATE
            if (vm.Id > 0)
            {
                subCategory = await _context.SubCategories
                    .Include(x => x.CategorySubCategories)
                    .FirstOrDefaultAsync(x => x.Id == vm.Id);

                if (subCategory == null)
                {
                    return NotFound();
                }

                subCategory.Name = vm.Name;
                subCategory.IsActive = vm.IsActive;

                // Remove old mappings
                if (subCategory.CategorySubCategories != null && subCategory.CategorySubCategories.Any())
                {
                    _context.CategorySubCategories.RemoveRange(subCategory.CategorySubCategories);
                    await _context.SaveChangesAsync(); // ✅ important
                }
            }
            else
            {
                // 👉 CREATE
                subCategory = new SubCategory
                {
                    Name = vm.Name,
                    IsActive = vm.IsActive
                };

                _context.SubCategories.Add(subCategory);
                await _context.SaveChangesAsync(); // needed for Id
            }

            // 👉 Add new mappings safely
            if (vm.SelectedCategoryIds != null && vm.SelectedCategoryIds.Any())
            {
                foreach (var catId in vm.SelectedCategoryIds)
                {
                    _context.CategorySubCategories.Add(new CategorySubCategory
                    {
                        CategoryId = catId,
                        SubCategoryId = subCategory.Id
                    });
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "SubCategory");
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.SubCategories
                .Include(x => x.CategorySubCategories)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data != null)
            {
                _context.CategorySubCategories.RemoveRange(data.CategorySubCategories);
                _context.SubCategories.Remove(data);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "SubCategory");
        }

        // Here the sub
    }
}

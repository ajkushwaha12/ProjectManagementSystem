using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductMangamentSystem.Models;
using ProductMangamentSystem.ViewModels;
using Student_Management_System.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
    
namespace ProductMangamentSystem.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string UploadsFolder = "uploads";

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Load Page
        public async Task<IActionResult> Index()
        {
            var vm = new ProductVM
            {
                Categories = await _context.Categories.ToListAsync(),
                SubCategories = await _context.SubCategories.ToListAsync(),
                Products = await _context.Products.ToListAsync(),

                Descriptions = new List<ProductDescriptionVM>(),
                Pdfs = new List<ProductPdfVM>(),
                SelectedSubCategoryIds = new List<int>()
            };

            return View(vm);
        }

        // POST: Create / Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = await _context.Categories.ToListAsync();
                vm.SubCategories = await _context.SubCategories.ToListAsync();
                vm.Products = await _context.Products.ToListAsync();
                return View("Index", vm);
            }

            Product product;

            // UPDATE
            if (vm.Id > 0)
            {
                product = await _context.Products.FindAsync(vm.Id);

                if (product == null)
                    return NotFound();

                product.Name = vm.Name;
                product.CategoryId = vm.CategoryId;
                product.ShortDescription = vm.ShortDescription;
                product.FeaturesHtml = vm.FeaturesHtml;
                product.IsActive = vm.IsActive;

                // Image update if provided
                if (vm.ProductImage1 != null)
                {
                    var imgName = $"{Guid.NewGuid()}{Path.GetExtension(vm.ProductImage1.FileName)}";
                    var path = "/uploads/" + imgName;
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", UploadsFolder);

                    if (!Directory.Exists(fullPath))
                        Directory.CreateDirectory(fullPath);

                    var filePath = Path.Combine(fullPath, imgName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ProductImage1.CopyToAsync(stream);
                    }
                    product.ImagePath = path;
                }

                // Remove old data
                _context.ProductSubCategories.RemoveRange(
                    _context.ProductSubCategories.Where(x => x.ProductId == vm.Id));

                _context.ProductDescriptions.RemoveRange(
                    _context.ProductDescriptions.Where(x => x.ProductId == vm.Id));

                _context.ProductPdfs.RemoveRange(
                    _context.ProductPdfs.Where(x => x.ProductId == vm.Id));

                await _context.SaveChangesAsync();
            }
            else
            {
                // CREATE
                product = new Product
                {
                    Name = vm.Name,
                    CategoryId = vm.CategoryId,
                    ShortDescription = vm.ShortDescription,
                    FeaturesHtml = vm.FeaturesHtml,
                    IsActive = vm.IsActive
                };

                // handle image
                if (vm.ProductImage1 != null)
                {
                    var imgName = $"{Guid.NewGuid()}{Path.GetExtension(vm.ProductImage1.FileName)}";
                    var path = "/uploads/" + imgName;
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", UploadsFolder);

                    if (!Directory.Exists(fullPath))
                        Directory.CreateDirectory(fullPath);

                    var filePath = Path.Combine(fullPath, imgName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ProductImage1.CopyToAsync(stream);
                    }
                    product.ImagePath = path;
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }

            // COMMON INSERT LOGIC

            // SubCategories
            if (vm.SelectedSubCategoryIds != null)
            {
                foreach (var subId in vm.SelectedSubCategoryIds)
                {
                    _context.ProductSubCategories.Add(new ProductSubCategory
                    {
                        ProductId = product.Id,
                        SubCategoryId = subId
                    });
                }
            }

            // Descriptions
            if (vm.Descriptions != null)
            {
                foreach (var d in vm.Descriptions)
                {
                    if (!string.IsNullOrWhiteSpace(d.Title) ||
                        !string.IsNullOrWhiteSpace(d.Heading) ||
                        !string.IsNullOrWhiteSpace(d.Description))
                    {
                        _context.ProductDescriptions.Add(new ProductDescription
                        {
                            ProductId = product.Id,
                            Title = d.Title,
                            Heading = d.Heading,
                            Description = d.Description
                        });
                    }
                }
            }

            // PDFs
            if (vm.Pdfs != null)
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", UploadsFolder);
                if (!Directory.Exists(fullPath))
                    Directory.CreateDirectory(fullPath);

                foreach (var p in vm.Pdfs)
                {
                    if (p.File != null)
                    {
                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(p.File.FileName)}";
                        var path = "/uploads/" + fileName;

                        var filePath = Path.Combine(fullPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await p.File.CopyToAsync(stream);
                        }

                        _context.ProductPdfs.Add(new ProductPdf
                        {
                            ProductId = product.Id,
                            Heading = p.Heading,
                            FilePath = path
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Product");
        }

        // GET: Edit 
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
                return RedirectToAction("Index", "Product");

            var vm = new ProductVM
            {
                Id = product.Id,
                Name = product.Name,
                CategoryId = product.CategoryId,
                ShortDescription = product.ShortDescription,
                FeaturesHtml = product.FeaturesHtml,
                IsActive = product.IsActive,

                Categories = await _context.Categories.ToListAsync(),
                SubCategories = await _context.SubCategories.ToListAsync(),

                SelectedSubCategoryIds = await _context.ProductSubCategories
                    .Where(x => x.ProductId == id)
                    .Select(x => x.SubCategoryId)
                    .ToListAsync(),

                Descriptions = await _context.ProductDescriptions
                    .Where(x => x.ProductId == id)
                    .Select(x => new ProductDescriptionVM
                    {
                        Title = x.Title,
                        Heading = x.Heading,
                        Description = x.Description
                    }).ToListAsync(),

                Pdfs = await _context.ProductPdfs
                    .Where(x => x.ProductId == id)
                    .Select(x => new ProductPdfVM
                    {
                        Heading = x.Heading
                    }).ToListAsync(),

                Products = await _context.Products.ToListAsync()
            };

            return View("Index", vm);
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product != null)
            {
                var sub = _context.ProductSubCategories.Where(x => x.ProductId == id);
                var desc = _context.ProductDescriptions.Where(x => x.ProductId == id);
                var pdf = _context.ProductPdfs.Where(x => x.ProductId == id);

                _context.ProductSubCategories.RemoveRange(sub);
                _context.ProductDescriptions.RemoveRange(desc);
                _context.ProductPdfs.RemoveRange(pdf);

                _context.Products.Remove(product);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Product");
        }
    }
}
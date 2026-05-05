using Microsoft.AspNetCore.Http;
using ProductMangamentSystem.Models;
using System.Collections.Generic;

namespace ProductMangamentSystem.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }

        // Basic
        public string Name { get; set; }
        public int CategoryId { get; set; }

        // Bind multi-select subcategories
        public List<int> SelectedSubCategoryIds { get; set; } = new();

        // File
        public IFormFile ProductImage1 { get; set; }

        public string ShortDescription { get; set; }

        // HTML features content
        public string FeaturesHtml { get; set; }

        public bool IsActive { get; set; }

        // Dynamic collections (client JS posts Descriptions[i].)
        public List<ProductDescriptionVM> Descriptions { get; set; } = new();
        public List<ProductPdfVM> Pdfs { get; set; } = new();

        // For drop-downs and product listing
        public List<Category> Categories { get; set; } = new();
        public List<SubCategory> SubCategories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
    }
}

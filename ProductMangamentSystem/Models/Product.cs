using System.Collections.Generic;

namespace ProductMangamentSystem.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public string ImagePath { get; set; }

        public string ShortDescription { get; set; }

        public string FeaturesHtml { get; set; }

        public bool IsActive { get; set; }

        // Navigation
        public List<ProductSubCategory> ProductSubCategories { get; set; } = new();
        public List<ProductDescription> ProductDescriptions { get; set; } = new();
        public List<ProductPdf> ProductPdfs { get; set; } = new();
    }
}

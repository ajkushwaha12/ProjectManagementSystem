using System.ComponentModel.DataAnnotations;

namespace ProductMangamentSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsActive { get; set; }

        public List<CategorySubCategory> CategorySubCategories { get; set; }
    }
}

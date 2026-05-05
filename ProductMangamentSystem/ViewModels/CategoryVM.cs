using ProductMangamentSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductMangamentSystem.ViewModels
{
    public class CategoryVM
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsActive { get; set; }

        public List<Category>? CategoryList { get; set; }
    }
}

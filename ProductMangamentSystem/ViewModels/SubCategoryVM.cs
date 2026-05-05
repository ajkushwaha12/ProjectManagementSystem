using ProductMangamentSystem.Models;

namespace ProductMangamentSystem.ViewModels
{
    public class SubCategoryVM
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public List<int>? SelectedCategoryIds { get; set; } = new();

        public List<Category>? Categories { get; set; }

        public List<SubCategory>? SubCategoryList { get; set; }
    }
}

namespace ProductMangamentSystem.Models
{
    public class SubCategory
    {
        public int Id { get; set; }
        public List<Category> Categories { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public List<CategorySubCategory> CategorySubCategories { get; set; }
    }
}

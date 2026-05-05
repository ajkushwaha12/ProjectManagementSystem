namespace ProductMangamentSystem.Models
{
    // Join entity for Product <-> SubCategory
    public class ProductSubCategory
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int SubCategoryId { get; set; }
        public SubCategory SubCategory { get; set; }
    }
}

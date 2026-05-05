namespace ProductMangamentSystem.Models
{
    public class ProductDescription
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string Title { get; set; }
        public string Heading { get; set; }
        public string Description { get; set; }
    }
}

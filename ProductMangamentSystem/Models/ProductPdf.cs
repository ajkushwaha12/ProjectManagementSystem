namespace ProductMangamentSystem.Models
{
    public class ProductPdf
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public string Heading { get; set; }
        public string FilePath { get; set; }
    }
}

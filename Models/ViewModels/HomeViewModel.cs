namespace LavazemArayeshi.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Product> SliderProducts { get; set; } = new();
        public List<Product> MostVisitedProducts { get; set; } = new();
        public List<Product> LatestProducts { get; set; } = new();
    }

    public class ProductDetailsViewModel
    {
        public Product Product { get; set; }
        public List<Category> Categories { get; set; } = new();
        public List<Product> MostVisitedProducts { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
        public Comment NewComment { get; set; } = new();
    }

    public class ArchiveViewModel
    {
        public Category Category { get; set; }
        public List<Category> Categories { get; set; } = new();
        public List<Product> MostVisitedProducts { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
    }
}

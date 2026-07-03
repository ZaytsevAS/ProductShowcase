
namespace ProductShowcase.Models
{
    public class Product(string productName, string imageName)
    {
        public string ImageName { get; } = imageName;

        public string ProductName { get; } = productName;
    }
}

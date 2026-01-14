using EcommerceMVC.Models;

namespace EcommerceMVC.Services
{
    public interface IProductServices
    {
        List<Product> GetProducts();
        Product? GetProductById(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
    }
}

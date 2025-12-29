using dami_website.Models;
using dami_website.Stores;

namespace dami_website.Services
{
    public class ProductService
    {
        public void AddProduct(ProductItem product)
        {
            int productId = ProductStore.Products.Count + 1;
            product.Id = productId;
            ProductStore.Products.Add(product);
        }

        public List<ProductItem> GetAllProducts()
        {
            return ProductStore.Products;
        }

        public ProductItem? GetProductById(int id)
        {
            return ProductStore.Products.FirstOrDefault(p => p.Id == id);
        }

        public void RemoveProduct(int id)
        {
            var product = GetProductById(id);
            if (product != null)
            {
                ProductStore.Products.Remove(product);
            }
        }
    }
}

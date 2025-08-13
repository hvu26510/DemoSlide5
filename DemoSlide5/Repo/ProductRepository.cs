using DemoSlide5.Models;

namespace DemoSlide5.Repo
{
    public class ProductRepository : IProductRepository
    {
        List<Product> products = new List<Product>()
        {
            new Product{ Id = 1, Name ="Sanpham1", Price = 10 },
             new Product{ Id = 2, Name ="Sanpham2", Price = 20 }
        };

        public List<Product> GetAll() => products;

        public Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product) => products.Add(product);
        public void Update(Product product)
        {
            var exists = GetById(product.Id);
            if (exists != null)
            {
                exists.Price = product.Price;
                exists.Name = product.Name;
            }
        }
        public void Delete(int id)
        {
            var exists = GetById(id);
            if (exists != null)
            {
                products.Remove(exists);
            }
        }
    }
}

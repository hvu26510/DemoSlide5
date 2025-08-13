using DemoSlide5.Models;

namespace DemoSlide5.Repo
{
    public interface IProductRepository
    {
        List<Product> GetAll();

        Product GetById(int id);

        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}

using DataProviderLib;

namespace FakeDataProviderLib;

public class FakeDataProvider : IDataProvider
{
    private readonly List<Product> products = new()
    {
        new Product { Id = 1, Title = "Ручка", Cost = 50 },
        new Product { Id = 2, Title = "Тетрадь", Cost = 80 }
    };

    public List<Product> GetProducts() => products.ToList();

    public void SaveProduct(Product product)
    {
        // Id = 0 означает новую запись
        if (product.Id == 0)
        {
            product.Id = products.Count == 0 ? 1 : products.Max(p => p.Id) + 1;
            products.Add(product);
        }
    }

    public void DeleteProduct(Product product)
    {
        products.RemoveAll(p => p.Id == product.Id);
    }
}
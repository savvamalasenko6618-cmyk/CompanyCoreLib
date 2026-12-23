namespace DataProviderLib;

public interface IDataProvider
{
    List<Product> GetProducts();
    void SaveProduct(Product product);
    void DeleteProduct(Product product);
}
using DataProviderLib;
using FakeDataProviderLib;

namespace DataProviderLib.Tests;

[TestClass]
[DoNotParallelize]
public class ProductTests
{
    [TestInitialize]
    public void Init()
    {
        // перед каждым тестом свежие данные
        Globals.DataProvider = new FakeDataProvider();
    }

    [TestMethod]
    public void Save_NewProduct_Added()
    {
        var product = new Product { Title = "Карандаш", Cost = 20 };

        product.Save();

        var products = Globals.DataProvider.GetProducts();
        Assert.AreEqual(3, products.Count);
        Assert.AreEqual(3, product.Id);
        CollectionAssert.Contains(products, product);
    }

    [TestMethod]
    public void Save_EmptyTitle_ExceptionThrown()
    {
        var product = new Product { Title = "", Cost = 20 };

        Assert.ThrowsExactly<ArgumentException>(() => product.Save());
        Assert.AreEqual(2, Globals.DataProvider.GetProducts().Count);
    }

    [TestMethod]
    public void Save_ZeroCost_ExceptionThrown()
    {
        var product = new Product { Title = "Карандаш", Cost = 0 };

        Assert.ThrowsExactly<ArgumentException>(() => product.Save());
        Assert.AreEqual(2, Globals.DataProvider.GetProducts().Count);
    }

    [TestMethod]
    public void Delete_ExistingProduct_Removed()
    {
        var product = Globals.DataProvider.GetProducts()[0];

        product.Delete();

        var products = Globals.DataProvider.GetProducts();
        Assert.AreEqual(1, products.Count);
        CollectionAssert.DoesNotContain(products, product);
    }

    [TestMethod]
    public void Delete_UnknownProduct_NothingRemoved()
    {
        var product = new Product { Id = 100, Title = "Нет такого", Cost = 1 };

        product.Delete();

        Assert.AreEqual(2, Globals.DataProvider.GetProducts().Count);
    }
}

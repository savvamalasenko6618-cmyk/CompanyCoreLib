namespace DataProviderLib;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Cost { get; set; }

    public void Save()
    {
        if (string.IsNullOrWhiteSpace(Title))
            throw new ArgumentException("Не заполнено название");

        if (Cost <= 0)
            throw new ArgumentException("Цена должна быть больше нуля");

        Globals.DataProvider.SaveProduct(this);
    }

    public void Delete()
    {
        Globals.DataProvider.DeleteProduct(this);
    }
}

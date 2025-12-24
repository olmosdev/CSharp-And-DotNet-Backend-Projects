var sale = new Sale();
var beer = new Beer();

Some(sale);
Some(beer);

// Execute anything that complies with the "ISave" contract
void Some(ISave save)
{
    save.Save();
}

// You can only extend one class but you can make implementations of many interfaces
// Interfaces are abstractions of something
interface ISale
{
    decimal Total {get; set;}
}

interface ISave
{
    public void Save();
}

public class Sale : ISale, ISave
{
    public decimal Total {get; set;}

    public void Save()
    {
        Console.WriteLine("Saved on database");
    }
}

public class Beer : ISave
{
    public void Save()
    {
        Console.WriteLine("Saved on service");
    }
}
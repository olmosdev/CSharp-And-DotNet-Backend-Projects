var sale = new SaleWithTax(15, 1.16M);// M or m
var message = sale.GetInfo();
Console.WriteLine(message);

class SaleWithTax : Sale
{
    public decimal Tax {get; set;}

    public SaleWithTax(decimal total, decimal tax) : base(total)
    {
        Tax = tax;
    }

    public override string GetInfo()
    {
        return "Total: " + Total + " Tax: " + Tax;
    }

    // Method overloading
    public string GetInfo(string message)
    {
        return message;
    }

    public string GetInfo(int a)
    {
        return a.ToString();
    }
}
class Sale 
{
    public decimal Total {get; set;}

    public Sale(decimal total) 
    {
        Total = total;
    }

    public virtual string GetInfo() // In order to be overwritten
    {
        return "Your total will be: " + Total;
    }
}
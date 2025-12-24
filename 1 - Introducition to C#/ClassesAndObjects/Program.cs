// Way to create an object
Sale sale = new Sale(15);
sale.Total = 10;

var sale2 = new Sale(15);

Sale sale3 = new(15);
var message = sale3.GetInfo();
Console.WriteLine(message);
Console.WriteLine(sale3.GetHiddenMessage());

class Sale {
    public decimal Total {get; set;}
    private string _HiddenMessage;

    public Sale(decimal total) 
    {
        // this.Total = total;
        Total = total;
        _HiddenMessage = "Hello!";
    }

    public string GetInfo()
    {
        return "Your total will be: " + Total;
    }

    public string GetHiddenMessage()
    {
        return _HiddenMessage;
    }
}
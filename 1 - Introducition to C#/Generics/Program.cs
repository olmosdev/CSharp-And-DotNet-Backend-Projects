var numbers = new MyList<int>(5);
var names = new MyList<string>(5);
var beers = new MyList<Beer>(3);

numbers.Add(1);
numbers.Add(2);
numbers.Add(3);
numbers.Add(4);
numbers.Add(5);
numbers.Add(6);
numbers.Add(7);
numbers.Add(8);
Console.WriteLine(numbers.GetContent());

names.Add("Veronica");
names.Add("Angela");
names.Add("Joselin");
names.Add("Vannesa");
names.Add("Crystal");
names.Add("Luisa");
Console.WriteLine(names.GetContent());

beers.Add(new Beer(){Name = "Erdinger", Price = 5});
beers.Add(new Beer(){Name = "Corona", Price = 1});
beers.Add(new Beer(){Name = "Delirium", Price = 10});
beers.Add(new Beer(){Name = "Paulaner", Price = 5});
Console.WriteLine(beers.GetContent());

public class MyList<T>
{
    private List<T> _list;
    private int _limit;

    public MyList(int limit)
    {
        _limit = limit;
        _list = new List<T>();
    }

    public void Add(T element)
    {
        if (_list.Count < _limit)
        {
            _list.Add(element);
        }
    }

    public string GetContent()
    {
        string content = "";
        foreach (var element in _list)
        {
            content += element + ", ";
        }

        return content;
    }
}

// All classes implicitly inherit from the "Object" class
public class Beer : object
{
    public string? Name {get; set;} // "?" = Null safety in C#
    public decimal Price {get; set;}

    public override string ToString()
    {
        return "Name: " + Name + " Price: " + Price;
    }
}
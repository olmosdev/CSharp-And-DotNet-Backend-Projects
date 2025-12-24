using System.Text.Json;

var vanessa = new People(){Name = "Vanessa", Age = 36};
Console.WriteLine(People.GetMessage());

string json = JsonSerializer.Serialize(vanessa);
Console.WriteLine(json);

string myJson = @"{
    ""Name"": ""Vanessa"",
    ""Age"": 36
}";

People? vane = JsonSerializer.Deserialize<People>(myJson);
Console.WriteLine(vane?.Name);
Console.WriteLine(vane?.Age);

public class People
{
    public string? Name {get; set;}
    public int Age {get; set;}

    public static string GetMessage() => "Hi there!";
}
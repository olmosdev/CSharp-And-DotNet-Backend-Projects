/*
A pure function does not alter things outside itself. It gives the same output if it always receives the same input.
Objectives: 
    Always return the same thing when the same input values ​​are given. 
    Do not alter an external element
*/
Console.WriteLine(Sub(2, 1));

int Sub(int a, int b)
{
    return a - b;
}

// This function returns the next day depending on the current day on which it is being executed. It will always return a different value.
DateTime GetTomorrow()
{
    return DateTime.Now.AddDays(1);
}

/*
DateTime is not a class or an object, it is a "struct". This means that its value is passed by value and not by reference (this is how C# works). If it were a
class or an object, it would be passed by reference or the function would be modified by something external, in which case it would no longer meet the concept 
of "Pure Function".
How does it work? It no longer depends on an internally calculated value but works with a given value.
*/
DateTime date = new DateTime(2023, 10, 1);
Console.WriteLine(GetTomorrow2(date));

DateTime GetTomorrow2(DateTime date)
{
    return date.AddDays(1);
}

// Another example (It is not a pure function)
/*var beer = new Beer(){Name = "guinness"}; // External element
Console.WriteLine(ToUpper(beer).Name);
Console.WriteLine(beer.Name);

Beer ToUpper(Beer beer)
{
    beer.Name = beer.Name.ToUpper();
    return beer;
}

class Beer
{
    public string Name {get; set;}
}*/

// Cloning technique thanks to the properties of the "records" (They can be cloned and are immutable)
// Same case as above but with a solution to make it a pure function
// In this case, we are just creating a new object since the class only has one property
// Using the previous case to turn it into an example with pure function
/*var beer = new Beer(){Name = "guinness"}; // External element
Console.WriteLine(ToUpper(beer).Name);
Console.WriteLine(beer.Name);

Beer ToUpper(Beer beer)
{   
    // In this way we do not modify the external element
    var beer2 = new Beer(){Name = beer.Name.ToUpper()};
    return beer2;
}

class Beer
{
    public string Name {get; set;}
}*/

// First class function: A function can be stored in a variable
var show = Show;
show("Pizza");

void Show(string message)
{
    Console.WriteLine(message);
}

// The "Action" type is a function that receives elements but does not return anything.
// Action<the type of parameter that the function receives>. It could be: Action<string, int, double, etc>
// This function is also known as a "higher order function" since it is a function that receives functions as parameters.
Some(show, "Cheeseburger");

void Some(Action<string> fn, string message)
{
    Console.WriteLine("Doing something before");
    // Callback
    fn(message);
    Console.WriteLine("Doing something after");
}

// Strings are immutable, everything you do to a string is a new string that you get as a result. The concept of a "pure function" is respected.
string Show2(string message)
{
    return message.ToUpper();
}

// "Func" is used to indicate that a function with parameters will be received and that it will return something.
// Func<>, here, the last element indicates what the function will return. It can be: Func<string, int, int, string>. Here it indicates that what the 
// function will return is a string.
var show2 = Show2;
Some2(show2, "Potato Chips");

void Some2(Func<string, string> fn, string message)
{
    Console.WriteLine("Doing something before");
    // Callback
    Console.WriteLine( fn(message));
    Console.WriteLine("Doing something after");
}

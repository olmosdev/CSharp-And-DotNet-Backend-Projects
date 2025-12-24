// Origin
var names = new List<string>() {"Ximena", "Victoria", "Teresa", "Alexandra", "Nancy"};

// Query
var namesResult = from n in names 
                    orderby n descending // If you don't write "descending" next to orderby, this is going to sort the items in ascending orderautomatically
                    select n;

// LINQ is executed until a foreach() is used, and it does not modify the original collection. LINQ consists of three parts: Source, Query, and Execution.
// Execution
foreach (var name in namesResult)
{
    Console.WriteLine(name);
}

// Make the order at this point (If there is a large amount of data, performance will be affected here.)
var namesResult2 = (from n in names 
                    orderby n ascending 
                    select n).ToList();

Console.WriteLine("");
foreach (var name in namesResult2)
{
    Console.WriteLine("-> " + name);
}

var namesResult3 = from n in names 
                    where n.Length > 5 && n.Length < 7
                    orderby n descending 
                    select n;

Console.WriteLine("");
foreach (var name in namesResult3)
{
    Console.WriteLine("->> " + name);
}

// LINQ is an extension of the C# language and transforms everything into functions
var namesResult4 = names.Where(n => n.Length > 5 && n.Length < 7)
                        .OrderByDescending(n => n)
                        .Select(d => d);

Console.WriteLine("");
foreach (var name in namesResult4)
{
    Console.WriteLine("->>> " + name);
}

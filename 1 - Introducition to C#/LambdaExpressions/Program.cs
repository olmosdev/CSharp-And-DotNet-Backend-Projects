// Func<int, int, int> sub = (int a, int b) => a - b;
Func<int, int, int> sub = (a, b) => a - b;

// Func<int, int> some = (a) => a * 2;
Func<int, int> some = a => a * 2;

// If we have mor lines of code
Func<int, int> some2 = a =>
{
    a = a + 1;
    return a * 5;
}; 

Console.WriteLine(sub(1, 4));

void MySome(Func<int, int, int> fn, int number)
{
    var result = fn(number, number);
    Console.WriteLine(result);
}

MySome((a, b) => a + b, 5);

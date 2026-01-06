
int Fibonacci(int n)
{
    if (n == 1)
        return 0;
    if (n == 2)
        return 1;
    return Fibonacci(n - 1) + Fibonacci(n - 2);
}
Console.WriteLine("Enter Fibonacci number order: ");
int order = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Fibonacci number of order {order} is {Fibonacci(order)}");


// See https://aka.ms/new-console-template for more information
int N;

Console.WriteLine("Digite um numero positivo maior que 20");

N = int.Parse(Console.ReadLine());

while(N >= 0)
{
    if (N % 3 == 0)
    {
        Console.WriteLine(N);

    }
    N--;
}



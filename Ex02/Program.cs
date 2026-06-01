// See https://aka.ms/new-console-template for more information
int i, s;
int soma = 0;
Console.WriteLine("Escreva o valor do numero inferior");
i = int.Parse(Console.ReadLine());

Console.WriteLine("Escreva o numero superior");
s = int.Parse(Console.ReadLine());

while (i <= s)
{
    {
        soma = soma + i;
        i++;
    }
}
    Console.WriteLine($"A soma dos números e:{soma}");


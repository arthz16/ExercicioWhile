// See https://aka.ms/new-console-template for more information
Console.Write("Digite o limite inferior: ");
int inferior = int.Parse(Console.ReadLine());

Console.Write("Digite o limite superior: ");
int superior = int.Parse(Console.ReadLine());

int soma = 0;

while (inferior <= superior)
{
    soma = soma + inferior;
    inferior++;
}

Console.WriteLine($"A soma dos números é: {soma}");

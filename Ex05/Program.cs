// See https://aka.ms/new-console-template for more information

int B, E;
int contador = 0, resultado = 1;

Console.WriteLine("Digite o valor da base");
B = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor do expoente");
E = int.Parse(Console.ReadLine());

while(contador < E)
{
    resultado = resultado * B;
    contador++;
}

Console.WriteLine($"O resultado de {B} elevado a {E} é: {resultado}");
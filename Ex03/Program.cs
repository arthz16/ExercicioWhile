// See https://aka.ms/new-console-template for more information
using static System.Runtime.InteropServices.JavaScript.JSType;

int tabuada, limite;
int calculo = 1;

Console.WriteLine("Qual tabuada voce deseja calcular?");
tabuada = int.Parse(Console.ReadLine());
Console.WriteLine("Limite de qual numero multiplicador");
limite = int.Parse(Console.ReadLine());

while(calculo <= limite)
{
    Console.WriteLine($"{tabuada} x {calculo} = {tabuada * calculo}");
    calculo++;
}

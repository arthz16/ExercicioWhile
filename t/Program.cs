// See https://aka.ms/new-console-template for more information
double nota, soma = 0, media;
int contador = 1;

while (contador <= 5)
{
    Console.WriteLine($"Digite a {contador}ª nota:");
    nota = double.Parse(Console.ReadLine());

    soma = soma + nota;
    contador++;
}

media = soma / 5;

Console.WriteLine($"Média final: {media}");

if (media >= 6.0)
{
    Console.WriteLine("Aluno aprovado!");
}
else
{
    Console.WriteLine("Aluno reprovado!");
}

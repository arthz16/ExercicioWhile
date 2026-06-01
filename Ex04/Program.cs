// See https://aka.ms/new-console-template for more information
double media, soma = 0, nota;
int contador = 1;

while (contador <= 5)
{
    Console.WriteLine($"Digite a {contador}° nota");
    nota = double.Parse( Console.ReadLine() );

    contador++;
    soma = soma + nota;
}

media = soma / 5;

Console.WriteLine("Sua media final foi:" + (media));

if (media >= 6.0)
{
    Console.WriteLine("Aluno aprovado");
}
else
{
    Console.WriteLine("Aluno Reprovado");
}



/*
Leia N números (o usuário decide quantos) e mostre:

Maior

Menor 

 */

Console.WriteLine("Quantos números deseja inserir?");
int qtdNumero = Convert.ToInt32(Console.ReadLine());
double maior = double.MinValue;
double menor = double.MaxValue;

for (int i = 0; i < qtdNumero; i++)
{
	Console.WriteLine("Escreva um número:");
	double numero = Convert.ToDouble(Console.ReadLine());
	if (numero > maior)
	{
		maior = numero;
	}
	if (numero < menor)
	{
		menor = numero;
	}
}

Console.WriteLine($"O maior número é: {maior}");
Console.WriteLine($"O menor número é: {menor}");
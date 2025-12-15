//Leia dois números e mostre qual é o maior ou se eles são iguais.

Console.WriteLine("Escreva o primeiro número:");
int num1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Escreva o segundo número:");
int num2 = Convert.ToInt32(Console.ReadLine());

if(num1 > num2) {
	Console.WriteLine($"O número {num1} é maior que o {num2}");
} else if(num2 > num1) { 
	Console.WriteLine($"O número {num2} é maior que o {num1}");
} else
{
	Console.WriteLine("Os números são iguais");
}

Console.ReadKey();
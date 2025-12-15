//Peça um número inteiro ao usuário e informe se ele é par ou ímpar.

Console.WriteLine("Escreva um número inteiro");
var numero = Convert.ToInt32(Console.ReadLine());

if (numero % 2 == 0) { 
	Console.WriteLine("O número é par");
} else { 
	Console.WriteLine("O número é ímpar");
}

Console.ReadKey();
/*

Leia uma nota de 0 a 10 e mostre:

Aprovado (≥ 7)

Recuperação (≥ 5 e < 7)

Reprovado (< 5)

Valide se a nota está fora do intervalo.

 */

Console.WriteLine("Escreva uma nota de 0 a 10:");
double nota = Convert.ToDouble(Console.ReadLine());

if (nota >= 7) {
	Console.WriteLine("Aprovado");
}
else if (nota >= 5 && nota < 7) {
	Console.WriteLine("Recuperação");
}
else if (nota < 5 && nota > 0) {
	Console.WriteLine("Reprovado");
} 
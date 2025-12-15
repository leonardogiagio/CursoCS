
using System.Runtime.Serialization;

Pessoa p1 = new Pessoa();
p1.Nome = "João";
p1.Idade = 25;
p1.Sexo = "Masculino";

Pessoa p2 = new()
{
    Nome = "Maria",
    Idade = 30,
    Sexo = "Feminino"
};

Console.WriteLine($"Nome: {p1.Nome}, Idade: {p1.Idade}, Sexo: {p1.Sexo}");
Console.WriteLine($"Nome: {p2.Nome}, Idade: {p2.Idade}, Sexo: {p2.Sexo}");


Console.ReadKey();
class Pessoa()
{
	public string? Nome;
	public int Idade;
	public string? Sexo;
}
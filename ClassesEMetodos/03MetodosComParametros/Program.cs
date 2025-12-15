Console.WriteLine("Métodos com Parametros");
Console.WriteLine();

MinhaClasse minhaClasse = new();

string nome = "Leonardo";
string dataAtual = DateTime.Now.ToString("dd/MM/yyyy");

minhaClasse.Saudacao(nome, dataAtual);

Aluno aluno = new();
aluno.Nome = "Maria";
aluno.Nota = 9.5;

Curso curso = new();
curso.Resultado(aluno);

Console.ReadKey();

class MinhaClasse
{
	public void Saudacao(string nome, string dataAtual)
	{
		Console.WriteLine($"Olá {nome}! Seja bem-vindo(a)!");
		Console.WriteLine($"Data atual: {dataAtual}");
	}
}

class Aluno
{
	public string? Nome;
	public double Nota;
}

class Curso
{
	public void Resultado(Aluno aluno)
	{
		Console.WriteLine($"Aluno: {aluno.Nome} - Nota: {aluno.Nota}");
	}
}
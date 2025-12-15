Console.WriteLine("Construtores");
Console.WriteLine();

Aluno aluno = new("Leonardo", 26, "Masculino", "S");

Console.WriteLine(aluno.Nome);
Console.WriteLine(aluno.Idade);
Console.WriteLine(aluno.Sexo);
Console.WriteLine(aluno.Aprovado);

class Aluno
{
    public Aluno(string nome) => this.Nome = nome;
    public Aluno(string nome, int idade, string sexo, string aprovado):this(nome)
	{
		this.Idade = idade;
		this.Sexo = sexo;
		this.Aprovado = aprovado;
	}

	public string? Nome;
	public int Idade;
	public string? Sexo;
	public string? Aprovado;
}
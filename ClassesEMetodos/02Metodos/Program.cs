Console.WriteLine("Métodos");
Console.WriteLine();

MinhaClasse minhaClasse = new MinhaClasse();

minhaClasse.Saudacao();

Console.ReadKey();


class MinhaClasse()
{
	public void Saudacao()
	{
		Console.WriteLine("Olá! Seja bem-vindo(a)!");
		DataAtual();
	}

	public void DataAtual()
	{
		Console.WriteLine($"Data atual: {DateTime.Now}");
	}
}
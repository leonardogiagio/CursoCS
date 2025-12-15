Console.WriteLine("This");

Teste t1 = new Teste();
t1.num1 = 10;
t1.num2 = 20;
t1.Exibir();

Teste t2 = new Teste();
t2.num1 = 40;
t2.num2 = 50;
t2.Exibir();

Console.ReadKey();


public class Teste
{
	public int num1;
	public int num2;

	public void PassarParametro(Teste t)
	{
        Console.WriteLine($"\nthis = {this}");
        Console.WriteLine($"num1 = {num1}");
        Console.WriteLine($"num2 = {num2}");
	}

	public void Exibir()
	{
        PassarParametro(this);
	}
}
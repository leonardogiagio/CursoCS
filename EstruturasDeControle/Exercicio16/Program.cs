/*
 Exercício 16 – Sistema simples de login

Usuário correto: admin

Senha correta: 123

Permita 3 tentativas.
Mostre:

“Acesso permitido”

ou “Acesso bloqueado”

 */

Console.WriteLine("Sistema de Login");
Console.WriteLine();

const int TENTATIVAS = 3;
const string USUARIO_CORRETO = "admin";
const string SENHA_CORRETA = "123";

int tentativasRestantes = TENTATIVAS;

while (tentativasRestantes > 0)
{
	Console.WriteLine("Digite o usuário:");
	string? usuario = Console.ReadLine();

	Console.WriteLine("Digite a senha:");
	string? senha = Console.ReadLine();

	if (usuario == USUARIO_CORRETO && senha == SENHA_CORRETA)
	{
		Console.WriteLine("Acesso permitido");
		break;
	}

	tentativasRestantes--;
	Console.WriteLine($"Usuário ou senha incorretos. Tentativas restantes: {tentativasRestantes}");

	if (tentativasRestantes == 0)
	{
		Console.WriteLine("Acesso bloqueado");
	}
}

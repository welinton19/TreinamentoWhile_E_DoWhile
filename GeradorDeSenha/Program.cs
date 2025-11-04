int senha;
int senhaGerada;

int op;
do
{
    Console.WriteLine("Bem vindo ao gerador de senhas!");
    Console.WriteLine("1 - Gerar Senha");
    Console.WriteLine("2- Chamar nova senha");
    Console.WriteLine("3- Sair");
    var opcao = Console.ReadLine();
    op = int.Parse(opcao);

    switch (op) 
    {
        case 1:
            Random random = new Random();
            senhaGerada = random.Next(1000, 9999);
            Console.WriteLine("Senha gerada:" + senhaGerada.ToString("D3"));
            break;
        case 2:
            Console.WriteLine("Deseja gerar uma nova senha?");
            Console.ReadLine();
            break;
        case 3:
            Console.WriteLine("Saindo do gerador de senhas. Até mais!");
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }
} while (op != 3);









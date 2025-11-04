int estoque = 100;
int adcionarEstoque;

int op;
do
{
    Console.WriteLine("Deseja adcicionar um produto ao estoque?");
    Console.WriteLine("1 - Sim");
    Console.WriteLine("0 - Não");

    op = int.Parse(Console.ReadLine());

    switch (op)
    {
                case 1:
            Console.WriteLine("Quantos produtos deseja adicionar ao estoque?");
            adcionarEstoque = int.Parse(Console.ReadLine());
            estoque += adcionarEstoque;
            Console.WriteLine($"Estoque atualizado: {estoque} produtos.");
            break;
        case 2:
            Console.WriteLine("Deseja continuar?");
            Console.ReadLine();
            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;

    }
} while (op != 1 && op != 0);
Console.WriteLine("-----------------------------------");

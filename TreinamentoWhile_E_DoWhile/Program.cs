int vendas;
Console.WriteLine( "Digite o valor das vendas (ou 0 para encerrar):  ");
vendas = int.Parse(Console.ReadLine());
int totalVendas = vendas;
while (true)
{
    var entrada = Console.ReadLine();
    if (!int.TryParse(entrada, out vendas))
    {
        Console.WriteLine("Entrada inválida. Digite um número inteiro (ou 0 para encerrar):");
        continue;
    }

    if (vendas == 0)
        break;

    totalVendas += vendas;
    Console.WriteLine("Digite o valor das vendas (ou 0 para encerrar):  ");

}
Console.WriteLine($"Total de vendas: {totalVendas}");





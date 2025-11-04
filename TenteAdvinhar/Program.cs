int secreto;
int tentativa;
Random random = new Random();
secreto = random.Next(1, 10);
Console.WriteLine("Bem vindo ao jogo de adivinhação!");
do
{
    Console.WriteLine("Tente adivinhar o número secreto entre 1 e 10:");
    tentativa = int.Parse(Console.ReadLine());
    if (tentativa < secreto)
    {
        Console.WriteLine("Muito baixo! Tente novamente.");
    }
    else if (tentativa > secreto)
    {
        Console.WriteLine("Muito alto! Tente novamente.");
    }
    else
    {
        Console.WriteLine("Parabéns! Você adivinhou o número secreto!");
    }
} while (tentativa != secreto);
Console.WriteLine("Fim do jogo. Obrigado por jogar!");
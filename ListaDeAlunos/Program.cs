

string[] listaAlunos = {
    "Ana Silva",
    "Bruno Souza",
    "Carla Pereira",
    "Daniel Costa",
    "Eduarda Lima"
};
Console.WriteLine("Digite o nome do Aluno:");
string nomeAluno = Console.ReadLine();
bool alunoEncontrado = false;
foreach (string aluno in listaAlunos)
{
    if (aluno.Equals(nomeAluno, StringComparison.OrdinalIgnoreCase))
    {
        alunoEncontrado = true;
        break;
    }
}
if (alunoEncontrado)
{
    Console.WriteLine($"Aluno {nomeAluno} encontrado na lista.");
}
else
{
    Console.WriteLine($"Aluno {nomeAluno} não encontrado na lista.");
}
Console.WriteLine("Fim do programa.");
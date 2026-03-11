using System;

class Program
{
    static void Main()
    {
        string[,] alunos = new string[5, 2];
        int opcao;
        int contador = 0;

        do
        {
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Mostrar média das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    if (contador < 5)
                    {
                        Console.Write("Nome do aluno: ");
                        alunos[contador, 0] = Console.ReadLine();
                        Console.Write("Nota do aluno: ");
                        alunos[contador, 1] = Console.ReadLine();
                        contador++;
                    }
                    else
                    {
                        Console.WriteLine("Limite de alunos atingido.");
                    }
                    break;

                case 2:
                    Console.WriteLine("Alunos cadastrados:");
                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine($"Nome: {alunos[i, 0]}, Nota: {alunos[i, 1]}");
                    }
                    break;

                case 3:
                    double soma = 0;
                    for (int i = 0; i < contador; i++)
                    {
                        soma += double.Parse(alunos[i, 1]);
                    }
                    double media = soma / contador;
                    Console.WriteLine($"Média das notas: {media}");
                    break;

                case 4:
                    Console.WriteLine("Saindo...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

        } while (opcao != 4);
    }
}
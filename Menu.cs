using System;

public static class Menu
{
    public static void ExibirMenuPrincipal()
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.Clear();

            Console.WriteLine("1 - Média de notas");
            Console.WriteLine("2 - Controle de idade da turma");
            Console.WriteLine("3 - Gastos da semana");
            Console.WriteLine("4 - Horas de estudo");
            Console.WriteLine("5 - Temperaturas registradas");
            Console.WriteLine("6 - Análise de números inteiros");
            Console.WriteLine("7 - Produtos e preços");
            Console.WriteLine("8 - Pesquisa de preferência");
            Console.WriteLine("9 - Lista de tarefas");
            Console.WriteLine("10 - Busca de estudante");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = int.Parse(Console.ReadLine()!);

            Console.Clear();

            if (opcao == 1)
                Atividade.Atividade01();
            else if (opcao == 2)
                Atividade.Atividade02();
            else if (opcao == 3)
                Atividade.Atividade03();
            else if (opcao == 4)
                Atividade.Atividade04();
            else if (opcao == 5)
                Atividade.Atividade05();
            else if (opcao == 6)
                Atividade.Atividade06();
            else if (opcao == 7)
                Atividade.Atividade07();
            else if (opcao == 8)
                Atividade.Atividade08();
            else if (opcao == 9)
                Atividade.Atividade09();
            else if (opcao == 10)
                Atividade.Atividade10();

            if (opcao != 0)
            {
                Console.WriteLine("Aperte qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }

        Console.Clear();
    }
}


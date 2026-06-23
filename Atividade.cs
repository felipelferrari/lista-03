public static class Atividade
{
    public static void Atividade01()
    {
        int qtdNotas = 5;

        double[] notas = new double[qtdNotas];

        double soma = 0;
        double media = 0;

        for (int i = 0; i < qtdNotas; i++)
        {
            Console.WriteLine("Informe a nota:");
            notas[i] = double.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 5; i++)
        {
            soma += notas[i];
        }

        // Cálculo da média
        media = soma / 5;

        // Saída
        Console.WriteLine("Soma das notas: " + soma);
        Console.WriteLine("Média final: " + media);
    }

    public static void Atividade02()
    {
        int[] idades = new int[8];
        int menores = 0, maiores = 0;

        for (int i = 0; i < 8; i++)
        {
            Console.Write("Informe a idade do estudante: ");
            idades[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 8; i++)
        {
            if (idades[i] < 18)
                menores++;
            else
                maiores++;
        }

        Console.WriteLine("Quantidade de menores de idade: " + menores);
        Console.WriteLine("Quantidade de maiores de idade: " + maiores);
    }
    public static void Atividade03()
    
{

    {
        double[] gastos = new double[7];
        double total = 0, maior, menor;

        for (int i = 0; i < 7; i++)
        {
            Console.Write("Informe o gasto do dia: ");
            gastos[i] = double.Parse(Console.ReadLine());
        }

        maior = menor = gastos[0];

        for (int i = 0; i < 7; i++)
        {
            total += gastos[i];

            if (gastos[i] > maior) maior = gastos[i];
            if (gastos[i] < menor) menor = gastos[i];
        }

        double media = total / 7;

        Console.WriteLine("Total gasto na semana: R$ " + total);
        Console.WriteLine("Média diária: R$ " + media);
        Console.WriteLine("Maior gasto: R$ " + maior);
        Console.WriteLine("Menor gasto: R$ " + menor);
    }
}
    public static void Atividade04()
    {
        double[] horas = new double[7];
        double total = 0;
        int meta = 0, naoMeta = 0;

        for (int i = 0; i < 7; i++)
        {
            Console.Write("Informe as horas estudadas no dia: ");
            horas[i] = double.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 7; i++)
        {
            total += horas[i];

            if (horas[i] >= 2)
                meta++;
            else
                naoMeta++;
        }

        Console.WriteLine("Total de horas: " + total);
        Console.WriteLine("Dias com meta atingida: " + meta);
        Console.WriteLine("Dias sem meta: " + naoMeta);
    }

    public static void Atividade05()
    {
        double[] temp = new double[6];
        double soma = 0;

        for (int i = 0; i < 6; i++)
        {
            Console.Write("Informe a temperatura: ");
            temp[i] = double.Parse(Console.ReadLine());
            soma += temp[i];
        }

        double media = soma / 6;
        int acima = 0;
        double maior = temp[0], menor = temp[0];

        for (int i = 0; i < 6; i++)
        {
            if (temp[i] > media) acima++;
            if (temp[i] > maior) maior = temp[i];
            if (temp[i] < menor) menor = temp[i];
        }

        Console.WriteLine("Média: " + media);
        Console.WriteLine("Dias acima da média: " + acima);
        Console.WriteLine("Maior temperatura: " + maior);
        Console.WriteLine("Menor temperatura: " + menor);
    }
     public static void Atividade06()
    {
        int[] num = new int[10];
        int pos = 0, neg = 0, zero = 0, par = 0, impar = 0;

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Informe um número: ");
            num[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 10; i++)
        {
            if (num[i] > 0) pos++;
            else if (num[i] < 0) neg++;
            else zero++;

            if (num[i] % 2 == 0) par++;
            else impar++;
        }

        Console.WriteLine("Positivos: " + pos);
        Console.WriteLine("Negativos: " + neg);
        Console.WriteLine("Zeros: " + zero);
        Console.WriteLine("Pares: " + par);
        Console.WriteLine("Ímpares: " + impar);
    }
     public static void Atividade07()
    {
        string[] nomes = new string[5];
        double[] precos = new double[5];
        double total = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Nome: ");
            nomes[i] = Console.ReadLine();

            Console.Write("Preço: ");
            precos[i] = double.Parse(Console.ReadLine());
        }

        double maior = precos[0], menor = precos[0];
        int iMaior = 0, iMenor = 0;

        for (int i = 0; i < 5; i++)
        {
            total += precos[i];

            if (precos[i] > maior)
            {
                maior = precos[i];
                iMaior = i;
            }

            if (precos[i] < menor)
            {
                menor = precos[i];
                iMenor = i;
            }
        }

        Console.WriteLine("Mais caro: " + nomes[iMaior] + " R$ " + maior);
        Console.WriteLine("Mais barato: " + nomes[iMenor] + " R$ " + menor);
        Console.WriteLine("Total: R$ " + total);
    }
     public static void Atividade08()
    {
        int[] votos = new int[12];
        int pizza = 0, hamburguer = 0, pastel = 0;

        for (int i = 0; i < 12; i++)
        {
            Console.Write("Informe o voto: ");
            votos[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 12; i++)
        {
            if (votos[i] == 1) pizza++;
            else if (votos[i] == 2) hamburguer++;
            else if (votos[i] == 3) pastel++;
        }

        Console.WriteLine("Pizza: " + pizza);
        Console.WriteLine("Hambúrguer: " + hamburguer);
        Console.WriteLine("Pastel: " + pastel);
    }
    public static void Atividade09()
    {
        string[] tarefas = new string[5];
        int[] prioridade = new int[5];
        int baixa = 0, media = 0, alta = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Tarefa: ");
            tarefas[i] = Console.ReadLine();

            Console.Write("Prioridade: ");
            prioridade[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 5; i++)
        {
            if (prioridade[i] == 1) baixa++;
            else if (prioridade[i] == 2) media++;
            else if (prioridade[i] == 3) alta++;
        }

        Console.WriteLine("Baixa: " + baixa);
        Console.WriteLine("Média: " + media);
        Console.WriteLine("Alta: " + alta);

        Console.WriteLine("Tarefas de alta prioridade:");
        for (int i = 0; i < 5; i++)
        {
            if (prioridade[i] == 3)
                Console.WriteLine("- " + tarefas[i]);
        }
    }
    public static void Atividade10()
    {
        string[] nomes = new string[8];
        string busca;
        bool encontrado = false;

        for (int i = 0; i < 8; i++)
        {
            Console.Write("Informe o nome: ");
            nomes[i] = Console.ReadLine();
        }

        Console.Write("Informe o nome para busca: ");
        busca = Console.ReadLine();

        for (int i = 0; i < 8; i++)
        {
            if (nomes[i] == busca)
            {
                Console.WriteLine("Encontrado na posição " + (i + 1));
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("Estudante não encontrado.");
        }
    }
}
































    
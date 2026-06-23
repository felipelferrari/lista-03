public class Menu
{
     public static void ExibirMenuPrincipal()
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
}
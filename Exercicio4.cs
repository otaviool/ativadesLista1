public class Exercicio4
{ public static void lerVetor(int[] vetor)
    {
        Console.WriteLine("Entre com os dados do vetor:");
        for (int i = 0; i < vetor.Length; i++)
        {
            Console.Write($"Array[{i}]:");
            vetor[i] = int.Parse(Console.ReadLine());
        }// fim for

    }
public static void gerarVetor(int[] vetor)
    {
        Random aleatorio = new Random();
        for (int i = 0; i < vetor.Length; i++)
            vetor[i] = aleatorio.Next(1, 100);

    }

    public static void mostrarVetor(int[] vetor)
    {
        Console.WriteLine("Dados do Vetor:");
        for (int i = 0; i < vetor.Length; i++)
            Console.Write("|" + vetor[i]);

    }
    public static void MaiorVetor(int[] vetor)
    {
        if (vetor.Length == 0)
        {
            throw new InvalidOperationException("O Vetor esta vazio");

        }
        int maior = vetor[0];
        for (int i = 1; i < vetor.Length; i++)
        {
            if (meuvetor[i] < maior)
            {
                maior = vetor[i];
            }
        }
        return maior;
    }
    
    public static void Main()
    {
        int n;
        Console.WriteLine("Entre com um tamanho do vetor:");
        n = int.Parse(Console.ReadLine());
        int[] meuVetor = new int[n];
        lerVetor(meuVetor);
        mostrarVetor(meuVetor);
       int menorValor = encontrarMenor(meuVetor);
        Console.WriteLine($"\nO maior valor no vetor é: {maiorValor}");
    }
    
}

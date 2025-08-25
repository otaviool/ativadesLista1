using System;
using minhaBiblioteca; 

public class Exercico2
{
  static int ContadorImpar(int[] vetor)
    {
        int contador = 0;
        for (int i = 0; i < vetor.Length; i++)
        {
            if (vetor[i]%2 != 0)
                contador++;
        }
        return contador;
    }
    static void Main()
    {
        int n;
        Console.WriteLine("Tamanho do vetor:");
        n = int.Parse(Console.ReadLine());
        int[]vetor = new int[n];
        Biblioteca.gerarVetor(vetor);
        Biblioteca.mostrarVetor(vetor);
        int qtdImpar = ContadorImpar(vetor);
        Console.WriteLine("Quantidade de Impares" + qtdImpar);

    }
}
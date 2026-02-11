
using System;

class Program
{
    static void Main()
    {
        Console.Write("Quanti numeri vuoi inserire? ");
        int n = int.Parse(Console.ReadLine());

        int[] vettore = new int[n];

        // for utilizzato per leggere i numeri uno a uno
        for (int i = 0; i < n; i++)
        {
            Console.Write("Inserisci il valore " + (i + 1) + ": ");
            vettore[i] = int.Parse(Console.ReadLine());
        }
        int risultato = 1;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (vettore[i] == vettore[j])
                {
                    risultato = 0;
                    break;
                }
            }

            if (risultato == 0) break; // Inutile continuare se ho già trovato un uguale
        }

        Console.WriteLine(risultato);
    }
}

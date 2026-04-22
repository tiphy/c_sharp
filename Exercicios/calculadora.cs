using System;
using System.Collections;
class Calculadora
{
    static void Main()
    {
        double n1,n2;
        int escolha;
        double res;

        Console.WriteLine("==== Calculadora simples ====");
        Console.Write("Escolha uma opcao: ");
        Console.Write("\n1 - soma\n2 - subtracao\n3 - multiplicacao\n4 - divisao\n\n ");
        escolha = Convert.ToInt32(Console.ReadLine());

        Console.Write("informe o primeiro numero: ");
        n1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("informe o segundo numero: ");
        n2 = Convert.ToInt32(Console.ReadLine());

        switch (escolha)
        {
            case 1:
            res = n1 + n2;
            Console.WriteLine("a soma de {0} + {1} = {2}", n1, n2, res);
            break;

            case 2:
            res = n1 - n2;
            Console.WriteLine("a subtracao de {0} - {1} = {2}", n1, n2, res);
            break;

            case 3:
            res= n1 * n2;
            Console.WriteLine("a multiplicacao de {0} X {1} = {2}", n1, n2, res);
            break;

            case 4:
            res = n1 / n2;
            Console.WriteLine("a divisao de {0} / {1} = {2}", n1, n2, res);
            break;
        }

    }
}


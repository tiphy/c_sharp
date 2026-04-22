using System;
using System.Diagnostics.Contracts;
using System.Linq.Expressions;
class Exercicios()
{
    static void Main(){
        Console.WriteLine("meia ou inteira: ");
        string tipo = Console.ReadLine();
        Console.WriteLine("informe a quantidae de ingrassos: ");
        int qnt = Convert.ToInt32(Console.ReadLine());
        double valor;

        if(tipo == "meia")
        {
            valor=(28.50 / 2) * qnt;
        }
        else
        {
            valor=28.50 * qnt;
        }
         
         Console.WriteLine("o total a pagar é " + valor);
    }
}
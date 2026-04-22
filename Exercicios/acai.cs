using System;
using System.Numerics;
class Acai
{
    static void Main()
    {
        double qntP, qntM, qntG; //cupom;

        Console.WriteLine("informe a quantidae de acais tam P: ");
        qntP = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("informe a quantidae de acais tam M: ");
        qntM = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("informe a quantidae de acais tam G: ");
        qntG = Convert.ToDouble(Console.ReadLine());

        //Console.WriteLine("informe o valor do cupom: ");
        //cupom = Convert.ToDouble(Console.ReadLine());

        double valor = (13.50 * qntP) + (15 * qntM) + (17.50 * qntG);
        // double total = (valor-(cupom / 100));

        Console.WriteLine("total a pagar é "+ valor);  

    }
}

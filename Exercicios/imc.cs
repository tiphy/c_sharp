using System;
class Imc
{
    static void Main()
    {
        Console.WriteLine("informe a sua altura: ");
        double altura = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("informe o seu peso: ");
        double peso = Convert.ToDouble(Console.ReadLine());

        double imc = peso / (altura * altura);

        if (imc < 18.5) {
           Console.WriteLine("abaixo do peso");
        } else if (imc >= 18.5 & imc <= 24.9) {
            Console.WriteLine("peso normal");
        } else if (imc > 29.9) {
            Console.WriteLine("sobrepeso");
        }

        Console.WriteLine("seu imc é {0}",imc);
        
    }
}
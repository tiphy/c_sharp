using System;
class Media
{
    static void Main()
    {
        Console.WriteLine("informe a primeira nota: ");
        int n1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("informe a segunda nota: ");
        int n2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("informe a terceira nota: ");
        int n3 = Convert.ToInt32(Console.ReadLine());

        int media = (n1 + n2 + n3)/3;
        

        if(media >= 6)
        {
            Console.WriteLine("a media do aluno é " + media);
            Console.WriteLine("o aluno passou? " + true);
        }
        else
        {
            Console.WriteLine("a media do aluno é " + media);
            Console.WriteLine("o aluno passou? " + false);
            
        }
    }
}
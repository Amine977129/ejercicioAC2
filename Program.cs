// See https://aka.ms/new-console-template for more information
using System.IO.Compression;
using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        //         int numero;
        //         Console.WriteLine("dame un numero entero:");
        //         numero = Convert.ToInt32(Console.ReadLine());
        //         if (numero > 0)
        //         {
        //             Console.WriteLine("numero es positivo");

        //         }
        //          if (numero < 0)
        //         {
        //             Console.WriteLine("numero es negativo");
        //         }
        // if(numero==0)
        //         {
        //             Console.WriteLine("numero es cero");
        //         }
        // Console.WriteLine("Fin de programma");

        // Ejercicio 2 — if / else if / else
        // int numero1, numero2;
        // Console.WriteLine("dame numero1");
        // numero1 = Convert.ToInt32(Console.ReadLine());
        // Console.WriteLine("dame numero2");
        // numero2 = Convert.ToInt32(Console.ReadLine());
        // if (numero1 > numero2)
        // {
        //     Console.WriteLine("numeo1 es Mayor" + numero1);
        // }
        // else if (numero1 < numero2)
        // {
        //     Console.WriteLine("numeo2es Mayor" + numero2);
        // }

        // else
        // {
        //     Console.WriteLine("numeos son eguals");
        // }
        // Console.WriteLine("Fin de programma");

        // Ejercicio 3 — if anidado

        //         int edad;
        //         Console.WriteLine("dame edad :");
        //         edad = Convert.ToInt32(Console.ReadLine());
        //         if (edad < 13)
        //         {
        //             Console.WriteLine("Es menor edad");

        //         }
        //         else if (edad >= 13 && edad <= 17)
        //         {

        //             Console.WriteLine("Es Adolescente");
        //         }

        //         else if (edad >= 18 && edad <= 64)
        //         {
        //             Console.WriteLine("Es Adulto");
        //         }

        //         else
        //         {
        //             Console.WriteLine("Es Mayor");
        //         }

        // Console.WriteLine("Fin de programma");



        // Ejercicio 4 — if anidado con condiciones compuestas


        //         string usuario;
        //         int contrasenya;
        //         Console.WriteLine("dame Nombre de Usuario:");
        //         usuario = Console.ReadLine();

        //         Console.WriteLine("dame Cotrasena:");
        //         contrasenya = Convert.ToInt32(Console.ReadLine());
        //         if (usuario=="admin"&& contrasenya == 1234)
        //         {
        //                 Console.WriteLine("Bienvenido, administrador.");
        //         }
        //         else
        //         {
        //             Console.WriteLine("Contraseña incorrecta” o “Usuario no reconocido");
        //         }
        //          Console.WriteLine("Fin de programma");
        // Ejercicio 5 — operador ternario

        //     int ano;
        //     Console.WriteLine("dame Un Ano :");
        //     ano = Convert.ToInt32(Console.ReadLine());
        //        if(ano % 100 == 0)
        //     {
        //         if(ano% 400==0)

        //             Console.WriteLine("  el  ANo bisiesto");
        //         else
        //             Console.WriteLine("NO bisiesto");
        //     }

        //     else if (ano % 4 == 0 )
        //     {
        //         Console.WriteLine("el Ano Es bisiesto");
        //     }


        //   Console.WriteLine("Fin de programma");

        int ano;
        Console.WriteLine("dame ano?");
        ano = Convert.ToInt32(Console.ReadLine());
        string resultado = (ano % 400 == 0) ? "bisiesto" : "nobisiesto";

        Console.WriteLine("el resultado es:" + resultado);
    }
  
}










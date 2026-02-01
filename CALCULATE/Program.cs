using System;
using System.Numerics;

namespace CALCULATE
{

    class program
    {

        static void Main(string[] args)
        {


            double a;
            double b;
            double suma;
            double resta;
            double division=0;
            double modulo=0;
            double multiplicacion;



            Console.WriteLine("Calculadora Basica");
            Console.WriteLine("Ingrese e; primer digito");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Inserte el segundo numero");
            b = double.Parse(Console.ReadLine());

            suma = a + b;
            resta = a - b;
            multiplicacion = a * b;

            if (b != 0)
            {
                division = a / b;
            }
            else
            {
                Console.WriteLine("Error, no se puede dividir etre 0");
            }
            if (b != 0)
            {
                modulo = a % b;

            }
            else
            {
                Console.WriteLine("ERROR MODULO 0");
            }

            Console.WriteLine("El resultado de su suma es:" + suma);
            Console.WriteLine("El resultado  de su resta es:"+ resta);
            Console.WriteLine("El resultado de su multiplicaccion es:" + multiplicacion);
            Console.WriteLine("El reusltadod de su division" + division);
            Console.WriteLine("El resultado  de su modulo es:" + modulo);



        }
    }
}
    

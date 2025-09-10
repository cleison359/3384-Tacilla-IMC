using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace _3384_Tacilla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Elabore un programa que calcule el IMC dados el peso y la altura y determine si es o no optimo para su salud,segun la interpretacion del IMC es optimo si se encuentra entra 20 y 25 */

            
            //ENTRADA (los datos necesarios para la resolucion del problema)
            float peso, altura, IMC; //80.5  1.81
            Console.WriteLine("ingrese su peso: ");
            peso = float.Parse(Console.ReadLine());
            Console.WriteLine("ingrese su altura(1.80)cm: ");
            altura = float.Parse(Console.ReadLine());
            //PROCESO (logica resolver el problema)

            //IMC = peso / (altura * altura);
            IMC = peso /(float) Math.Pow(altura, 2);

            //SALIDA (mostrar el resultado)
            if (IMC>30)//true = estas gordo mano >3;
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("estas gordo mano estas obeso");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (IMC >= 25)
            {
               Console.ForegroundColor = ConsoleColor.Red;
               Console.WriteLine("has ejercicio mano, estas con sobre peso");
               Console.ForegroundColor = ConsoleColor.White;
            }
            else if (IMC >= 18.5)
            {
               Console.ForegroundColor = ConsoleColor.Green;
               Console.WriteLine("estas normal sigue asi");
               Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
               Console.ForegroundColor = ConsoleColor.Red;
               Console.WriteLine("ya te arrancas mano, comeee");
               Console.ForegroundColor = ConsoleColor.White;
            }
                


            Console.WriteLine("tu IMC es: " + IMC);


            Console.ReadKey();
        }
    }
}

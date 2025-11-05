using System;

namespace EJERC.LABORAT_SEM12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Libreria l = new Libreria();

            do
            {
                Console.Clear();
                Console.WriteLine("*** SISTEMA DE REGISTRO DE LIBRO ***\n");
                Console.WriteLine("MENÚ DE OPCIONES");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("0. Salir\n");

                int opc;

                // VALIDAR OPCIÓN
                while (true)
                {
                    Console.Write("Ingrese una opción: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else
                        Console.WriteLine("Ingrese una opción válida (0 - 4)!!\n");
                }

                // EJECUTAR OPCIÓN
                switch (opc)
                {
                    case 0: Console.WriteLine("\nGracias por utilizar el sistema."); return;
                    case 1: l.registrar(); break;
                    case 2: l.mostrar(); break;
                    case 3: l.modificar(); break;
                    case 4: l.eliminar(); break;
                }

                // PREGUNTAR SI DESEA CONTINUAR
                while (true)
                {
                    Console.Write("\n¿Desea continuar? (s/n): ");
                    conti = Console.ReadLine().ToLower();

                    if (conti == "s" || conti == "n")
                        break;
                    else
                        Console.WriteLine("Ingrese solo 's' o 'n'!!\n");
                }

            } while (conti == "s");

            Console.WriteLine("\nGracias por utilizar el sistema.");
        }
    }
}



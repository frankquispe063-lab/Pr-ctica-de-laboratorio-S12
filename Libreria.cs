using System;

namespace EJERC.LABORAT_SEM12
{
    internal class Libreria
    {
        string[] nombres = new string[0];
        decimal[] precios = new decimal[0];
        int pos = 0;

        public void registrar()
        {
            string nom;
            decimal pre;
            bool repetido;

            Console.WriteLine("\n=== REGISTRAR LIBRO ===");

            // INGRESO DEL NOMBRE
            do
            {
                repetido = false;
                Console.Write("Ingrese nombre del libro: ");
                nom = Console.ReadLine();

                if (nom == "")
                {
                    Console.WriteLine("El nombre no puede estar vacío!!\n");
                }
                else
                {
                    for (int i = 0; i < nombres.Length; i++)
                    {
                        if (nombres[i].ToLower() == nom.ToLower())
                        {
                            repetido = true;
                            Console.WriteLine("El libro ya existe!!\n");
                            break;
                        }
                    }
                }
            } while (nom == "" || repetido);

            // INGRESO DEL PRECIO
            bool precioValido = false;
            do
            {
                Console.Write("Ingrese precio del libro: ");
                if (decimal.TryParse(Console.ReadLine(), out pre))
                {
                    if (pre < 0)
                        Console.WriteLine("El precio no puede ser negativo!!\n");
                    else if (pre > 1000)
                        Console.WriteLine("El precio máximo es 1000!!\n");
                    else
                        precioValido = true;
                }
                else
                {
                    Console.WriteLine("Ingrese un número válido!!\n");
                }
            } while (!precioValido);

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[pos] = nom;
            precios[pos] = pre;
            pos++;

            Console.WriteLine("\nLibro registrado correctamente.");
        }

        public void mostrar()
        {
            Console.WriteLine("\n=== MOSTRAR LIBROS ===");
            if (nombres.Length == 0)
                Console.WriteLine("No hay libros registrados.\n");
            else
            {
                Console.WriteLine("POS\tNOMBRE\t\tPRECIO");
                for (int i = 0; i < nombres.Length; i++)
                    Console.WriteLine(i + "\t" + nombres[i] + "\t\tS/ " + precios[i]);
            }
        }

        public void modificar()
        {
            Console.WriteLine("\n=== MODIFICAR LIBRO ===");
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.\n");
            }
            else
            {
                Console.Write("Ingrese el nombre del libro a modificar: ");
                string buscar = Console.ReadLine();
                int indice = -1;

                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i].ToLower() == buscar.ToLower())
                    {
                        indice = i;
                        break;
                    }
                }

                if (indice == -1)
                    Console.WriteLine("\nNo se encontró el libro.\n");
                else
                {
                    Console.WriteLine("Libro encontrado: " + nombres[indice] + " - S/ " + precios[indice]);

                    // NUEVO NOMBRE
                    string nuevoNom;
                    bool repetido;
                    do
                    {
                        repetido = false;
                        Console.Write("Ingrese nuevo nombre: ");
                        nuevoNom = Console.ReadLine();

                        if (nuevoNom == "")
                            Console.WriteLine("El nombre no puede estar vacío!!\n");
                        else
                        {
                            for (int i = 0; i < nombres.Length; i++)
                            {
                                if (nombres[i].ToLower() == nuevoNom.ToLower() && i != indice)
                                {
                                    repetido = true;
                                    Console.WriteLine("Ese nombre ya existe!!\n");
                                    break;
                                }
                            }
                        }
                    } while (nuevoNom == "" || repetido);

                    // NUEVO PRECIO
                    decimal nuevoPre;
                    bool valido = false;
                    do
                    {
                        Console.Write("Ingrese nuevo precio: ");
                        if (decimal.TryParse(Console.ReadLine(), out nuevoPre))
                        {
                            if (nuevoPre < 0)
                                Console.WriteLine("El precio no puede ser negativo!!\n");
                            else if (nuevoPre > 1000)
                                Console.WriteLine("El precio máximo es 1000!!\n");
                            else
                                valido = true;
                        }
                        else
                            Console.WriteLine("Ingrese un número válido!!\n");
                    } while (!valido);

                    nombres[indice] = nuevoNom;
                    precios[indice] = nuevoPre;
                    Console.WriteLine("\nLibro modificado correctamente.");
                }
            }
        }

        public void eliminar()
        {
            Console.WriteLine("\n=== ELIMINAR LIBRO ===");
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.\n");
            }
            else
            {
                Console.Write("Ingrese el nombre del libro a eliminar: ");
                string eliminar = Console.ReadLine();
                int indice = -1;

                for (int i = 0; i < nombres.Length; i++)
                {
                    if (nombres[i].ToLower() == eliminar.ToLower())
                    {
                        indice = i;
                        break;
                    }
                }

                if (indice == -1)
                    Console.WriteLine("\nEl libro no existe.\n");
                else
                {
                    for (int j = indice; j < nombres.Length - 1; j++)
                    {
                        nombres[j] = nombres[j + 1];
                        precios[j] = precios[j + 1];
                    }

                    Array.Resize(ref nombres, nombres.Length - 1);
                    Array.Resize(ref precios, precios.Length - 1);
                    pos--;

                    Console.WriteLine("\nLibro eliminado correctamente.");
                }
            }
        }
    }
}




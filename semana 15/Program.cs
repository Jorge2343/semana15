using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace semana15_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Semana 15 - Fundamentos");
            Console.WriteLine("Jorge Rodrigo Cortez Rosell");
            Console.WriteLine(DateTime.Now.AddHours(0));

            menu();
        }

        static void menu()
        {
            int op;
            int fil = 0, col = 0;

            int[,] matriznumeros = new int[0, 0];
            int[,] matriznumerosaleatorios = new int[0, 0];

            do
            {
                Console.WriteLine("════ Arreglos bidimensionales ═══");
                Console.WriteLine("1. Leer filas y Columnas");
                Console.WriteLine("2. Leer Matriz");
                Console.WriteLine("3. Generar Matriz");
                Console.WriteLine("4. Mostrar Matriz");
                Console.WriteLine("5. Mostrar Matriz Aleatoria");
                Console.WriteLine("6. Contar ceros(0)");
                Console.WriteLine("7. Sumar Filas");
                Console.WriteLine("8. Contar Pares e Impares");
                Console.WriteLine("9. Transpuesta de una Matriz");
                Console.WriteLine("10. Sumar 2 matrices");
                Console.WriteLine("11. Restar 2 matrices");
                Console.WriteLine("0. Salir");
                Console.WriteLine("Seleccione una opcion");

                op = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (op)
                {
                    case 1:
                        Console.WriteLine("Especificando Matriz numeros");
                        Console.WriteLine("Ingresar la cantidad de filas");
                        fil = int.Parse(Console.ReadLine());

                        Console.WriteLine("Ingresar la cantidad de columnas");
                        col = int.Parse(Console.ReadLine());

                        Console.WriteLine($"Se generara matriz Z [{fil}x{col}]");
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 2:
                        Console.WriteLine("Registrando Matriz numeros manualmente");
                        matriznumeros = new int[fil, col];
                        leer_matriz(matriznumeros);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 3:
                        Console.WriteLine("Generando Matriz Aleatorio");
                        matriznumerosaleatorios = new int[fil, col];
                        generar_matriz(matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 4:
                        Console.WriteLine("Mostrar Matriz numeros registrados");
                        mostrar_matriz(matriznumeros);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 5:
                        Console.WriteLine("Mostrar Matriz numeros aleatorio");
                        mostrar_matriz(matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 6:
                        Console.WriteLine("Contar cantidad de Ceros(0) en la matriz ");
                        mostrar_matriz(matriznumeros);
                        contar_ceros(matriznumeros);
                        break;

                    case 7:
                        Console.WriteLine("Promedio por fila:");
                        promedio_filas(matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 8:
                        Console.WriteLine("Contar pares e Impares matriz");
                        contar_pares_e_impares(matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 9:
                        Console.WriteLine("Transpuesta de una Matriz");
                        transpuesta(matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 10:
                        Console.WriteLine("Suma de 2 matrices");
                        suma_2_matices(matriznumerosaleatorios, matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 11:
                        Console.WriteLine("Resta de 2 matrices");
                        restar_2_matices(matriznumerosaleatorios, matriznumerosaleatorios);
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa");
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;

                    default:
                        Console.WriteLine("Opcion no valida");
                        Console.WriteLine("Jorge Rodrigo Cortez Rosell");
                        Console.WriteLine(DateTime.Now.AddHours(0));
                        break;
                }

            } while (op != 0);
        }


        static void leer_matriz(int[,] w)
        {
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"Par [{i},{j}] = ");
                    w[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        static void generar_matriz(int[,] w)
        {
            Random aleatorio = new Random();
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    w[i, j] = aleatorio.Next(0, 101);
                }
            }
        }

        static void mostrar_matriz(int[,] w)
        {
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write(w[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

       
        static void contar_ceros(int[,] w)
        {
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);
            int contador = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (w[i, j] == 0)
                        contador++;
                }
            }

            Console.WriteLine($"Total de ceros: {contador}");
        }

        static void promedio_filas(int[,] w)
        {
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                int suma = 0;
                for (int j = 0; j < columnas; j++)
                {
                    suma += w[i, j];
                }
                Console.WriteLine($"Fila {i} # suma = {suma} # Promedio = {(float)suma / columnas}");
            }
        }

        
        static void contar_pares_e_impares(int[,] w)
        {
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);
            int pares = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (w[i, j] % 2 == 0) pares++;
                }
            }

            int impares = filas * columnas - pares;

            Console.WriteLine($"Total Pares = {pares}");
            Console.WriteLine($"Total Impares = {impares}");
        }

        static void transpuesta(int[,] w)
        {
            int filas = w.GetLength(0);
            int columnas = w.GetLength(1);

            int[,] temp = new int[columnas, filas];

            for (int i = 0; i < filas; i++)
                for (int j = 0; j < columnas; j++)
                    temp[j, i] = w[i, j];

            Console.WriteLine("____ Matriz Traspuesta _____");
            mostrar_matriz(temp);
        }

        static void suma_2_matices(int[,] y, int[,] z)
        {
            int filas = y.GetLength(0);
            int columnas = y.GetLength(1);
            int[,] suma = new int[filas, columnas];

            for (int i = 0; i < filas; i++)
                for (int j = 0; j < columnas; j++)
                    suma[i, j] = y[i, j] + z[i, j];

            Console.WriteLine("____ Suma de matrices _____");
            mostrar_matriz(suma);
        }

        static void restar_2_matices(int[,] y, int[,] z)
        {
            int filas = y.GetLength(0);
            int columnas = y.GetLength(1);
            int[,] restar = new int[filas, columnas];

            for (int i = 0; i < filas; i++)
                for (int j = 0; j < columnas; j++)
                    restar[i, j] = y[i, j] - z[i, j];

            Console.WriteLine("____ Resta de matrices _____");
            mostrar_matriz(restar);
        }
    }
}

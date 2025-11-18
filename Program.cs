using System.Numerics;

internal class Program
{
    private static void Main(string[] args)
    {
        //ACTIVIDAD 1

        // int[][] estadio = {
        // new int[] { 1, 1, 1, 0, 1, 1 },
        // new int[] { 1, 0, 1, 1 },
        // new int[] { 0, 0, 1 },
        // new int[] { 1, 1 }
        // };
        // int ocupada = 0;
        // int ocupadaTotal = 0;
        // int vueltas = 0;
        // int[] total = new int[2];

        // for (int i = 0; i < estadio.Length; i++)
        // {
        //     ocupada = 0;
        //     for (int j = 0; j < estadio[i].Length; j++)
        //     {
        //         if (estadio[i][j] == 1)
        //         {
        //             ocupada++;
        //             ocupadaTotal++;
        //         }
        //         vueltas++;
        //     }
        //     if (total[1] < ocupada)
        //     {
        //         total[0] = i;
        //         total[1] = ocupada;
        //     }
        // }
        // System.Console.WriteLine($"La fila con mas asientos ocupadas {total[0]} con un total de: {total[1]}");
        // System.Console.WriteLine($"{((double)ocupadaTotal / vueltas) * 100}%");


        //ACTIVIDAD 2

        // int[][] parking = {
        //     new int[] { 1, 1, 0, 0 },
        //     new int[] { 1, 1, 1 },
        //     new int[] { 0, 0 },
        //     new int[] { 1 }
        // };
        // int fila = 0;
        // int columna = 0;

        // for (int i = 0; i < parking.Length; i++)
        // {
        //     for (int j = 0; j < parking[i].Length; j++)
        //     {
        //         System.Console.Write($"{parking[i][j]} ");
        //     }
        //     System.Console.WriteLine();
        // }

        // System.Console.WriteLine("Dame una fila: ");
        // fila = Convert.ToInt32(Console.ReadLine());

        // System.Console.WriteLine("Dame una columna: ");
        // columna = Convert.ToInt32(Console.ReadLine());

        // if (parking[fila][columna] == 1)
        // {
        //     parking[fila][columna] = 0;
        // }
        // else
        // {
        //     parking[fila][columna] = 1;
        // }

        // for (int i = 0; i < parking.Length; i++)
        // {
        //     for (int j = 0; j < parking[i].Length; j++)
        //     {
        //         System.Console.Write($"{parking[i][j]} ");
        //     }
        //     System.Console.WriteLine();
        // }


        //ACTIVIDAD 3

        // int[][] produccion = {
        //     new int[] { 12, 15, 10, 9 },
        //     new int[] { 20, 18, 22 },
        //     new int[] { 10, 11 },
        //     new int[] { 25, 32, 33, 33 }
        // };
        // int totalSuma = 0;
        // int[] comprovante = new int[2]; // [0] = índice de línea más productiva, [1] = total de esa línea
        // int[] lineas = new int[produccion.Length];

        // for (int i = 0; i < produccion.Length; i++)
        // {
        //     int linea = 0;
        //     for (int j = 0; j < produccion[i].Length; j++)
        //     {
        //         totalSuma += produccion[i][j];
        //         linea += produccion[i][j];
        //     }
        //     lineas[i] = linea;

        //     if (linea > comprovante[1])
        //     {
        //         comprovante[0] = i;
        //         comprovante[1] = linea;
        //     }
        // }

        // System.Console.WriteLine($"La suma total es de: {totalSuma}");

        // for (int i = 0; i < lineas.Length; i++)
        // {
        //     System.Console.WriteLine($"La línea {i} tiene un total de: {lineas[i]}");
        // }

        // System.Console.WriteLine($"La línea más productiva es la {comprovante[0]} con un total de: {comprovante[1]}");


        //ACTIVIDAD 4

        // int[][] notas = {
        //     new int[] { 7, 8, 6, 9 },
        //     new int[] { 5, 6, 7 },
        //     new int[] { 9, 9 },
        //     new int[] { 10 }
        // };
        // int estudiante;
        // int suma = 0;
        // int total = 0;
        // int contador = 0;
        // int suma2 = 0;
        // int total2 = 0;


        // System.Console.WriteLine("Dame el numero de un estudiante: ");
        // estudiante = Convert.ToInt32(Console.ReadLine());

        // for (int i = 0; i < notas[estudiante].Length; i++)
        // {
        //     suma += notas[estudiante][i];
        // }

        // System.Console.WriteLine($"El estudiante {estudiante}, tiene una media de {suma / notas[estudiante].Length}");

        // for (int i = 0; i < notas.Length; i++)
        // {
        //     for (int j = 0; j < notas[i].Length; j++)
        //     {
        //         total += notas[i][j];
        //         contador++;
        //     }
        // }

        // System.Console.WriteLine($"La media total de la clase es de: {total / contador}");

        // for (int i = 0; i < 4; i++)
        // {
        //     suma2 = 0;
        //     for (int j = 0; j < notas[i].Length; j++)
        //     {
        //         suma2 += notas[i][j];
        //     }

        //     suma2 = suma2 / notas[i].Length;

        //     if (suma2 > total2)
        //     {
        //         total2 = suma2;
        //     }
        // }
        // System.Console.WriteLine($"La media mas alta es de: {total2}");
    }
}

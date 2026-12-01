using System;
using System.Globalization;

/// <summary>
/// Actividad práctica: gestión de calificaciones con una matriz double de 5 x 3.
/// Estructuras de Datos I - Matrices en C#
///
/// Requerimientos que cubre este programa:
///  1. Solicita las calificaciones por teclado.
///  2. Valida que cada nota sea un número entre 0 y 5.
///  3. Muestra la matriz completa de calificaciones.
///  4. Calcula el promedio de cada estudiante.
///  5. Identifica al estudiante con el promedio más alto.
///  6. Calcula el promedio general del grupo.
///  7. Cuenta estudiantes aprobados y reprobados.
///  8. Calcula el promedio de cada corte académico.
/// </summary>
class Program
{
    // ---------- Constantes del problema ----------
    const int ESTUDIANTES = 5;          // filas de la matriz
    const int CORTES = 3;               // columnas de la matriz
    const double NOTA_MINIMA = 0.0;
    const double NOTA_MAXIMA = 5.0;
    const double NOTA_APROBACION = 3.0; // se aprueba con 3,0 o más
    const double TOLERANCIA = 1e-9;     // evita errores de redondeo al comparar doubles

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Declaración e inicialización: matriz double de 5 filas x 3 columnas
        double[,] notas = new double[ESTUDIANTES, CORTES];

        Console.WriteLine("=== GESTIÓN DE CALIFICACIONES ===");
        Console.WriteLine("Ingrese notas entre 0 y 5 (puede usar punto o coma decimal).\n");

        // Requerimientos 1 y 2: captura y validación
        LeerNotas(notas);

        // Requerimiento 3: mostrar la matriz completa
        MostrarMatriz(notas);

        // Requerimiento 4: promedio de cada estudiante
        double[] promedios = CalcularPromediosPorEstudiante(notas);
        MostrarPromediosPorEstudiante(promedios);

        // Requerimiento 5: estudiante con el promedio más alto
        MostrarMejorEstudiante(promedios);

        // Requerimiento 6: promedio general del grupo
        double promedioGeneral = CalcularPromedioGeneral(notas);
        Console.WriteLine($"\nPromedio general del grupo: {promedioGeneral:F2}");

        // Requerimiento 7: aprobados y reprobados
        MostrarAprobadosYReprobados(promedios);

        // Requerimiento 8: promedio de cada corte
        MostrarPromediosPorCorte(notas);
    }

    // ------------------------------------------------------------------
    // Captura y validación de datos
    // ------------------------------------------------------------------

    /// <summary>Recorre la matriz con ciclos anidados y llena cada posición.</summary>
    static void LeerNotas(double[,] notas)
    {
        for (int i = 0; i < notas.GetLength(0); i++)
        {
            Console.WriteLine($"--- Estudiante {i + 1} ---");
            for (int j = 0; j < notas.GetLength(1); j++)
            {
                notas[i, j] = LeerNota(i + 1, j + 1);
            }
        }
    }

    /// <summary>
    /// Pide una nota y repite la pregunta hasta que el dato sea un número válido
    /// entre 0 y 5. Acepta "3.5" y "3,5" sin depender de la configuración regional.
    /// </summary>
    static double LeerNota(int estudiante, int corte)
    {
        while (true)
        {
            Console.Write($"  Corte {corte}: ");
            string entrada = Console.ReadLine();

            if (entrada == null)
            {
                // No hay más datos de entrada (por ejemplo, se cerró la consola)
                Console.WriteLine("\nNo se recibió más información. Fin del programa.");
                Environment.Exit(1);
            }

            // Se unifica el separador decimal y se usa cultura invariante
            entrada = entrada.Trim().Replace(',', '.');

            if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double nota)
                && nota >= NOTA_MINIMA && nota <= NOTA_MAXIMA)
            {
                return nota;
            }

            Console.WriteLine("  Dato inválido: escriba un número entre 0 y 5 (ejemplo: 3.5).");
        }
    }

    // ------------------------------------------------------------------
    // Presentación de la matriz
    // ------------------------------------------------------------------

    static void MostrarMatriz(double[,] notas)
    {
        Console.WriteLine("\n=== MATRIZ DE CALIFICACIONES ===");

        // Encabezado
        Console.Write("Estudiante".PadRight(12));
        for (int j = 0; j < notas.GetLength(1); j++)
            Console.Write(("Corte " + (j + 1)).PadLeft(10));
        Console.WriteLine();

        // Filas con datos
        for (int i = 0; i < notas.GetLength(0); i++)
        {
            Console.Write((i + 1).ToString().PadRight(12));
            for (int j = 0; j < notas.GetLength(1); j++)
                Console.Write(notas[i, j].ToString("F2").PadLeft(10));
            Console.WriteLine();
        }
    }

    // ------------------------------------------------------------------
    // Cálculos
    // ------------------------------------------------------------------

    /// <summary>Promedio de cada fila (estudiante). Los tres cortes pesan igual.</summary>
    static double[] CalcularPromediosPorEstudiante(double[,] notas)
    {
        int filas = notas.GetLength(0);
        int columnas = notas.GetLength(1);
        double[] promedios = new double[filas];

        for (int i = 0; i < filas; i++)
        {
            double suma = 0; // el acumulador se reinicia en cada fila
            for (int j = 0; j < columnas; j++)
                suma += notas[i, j];

            promedios[i] = suma / columnas;
        }
        return promedios;
    }

    /// <summary>Promedio de todas las notas de la matriz.</summary>
    static double CalcularPromedioGeneral(double[,] notas)
    {
        double suma = 0;
        for (int i = 0; i < notas.GetLength(0); i++)
            for (int j = 0; j < notas.GetLength(1); j++)
                suma += notas[i, j];

        return suma / notas.Length; // Length = total de elementos (15)
    }

    static bool EstaAprobado(double promedio)
    {
        return promedio >= NOTA_APROBACION - TOLERANCIA;
    }

    // ------------------------------------------------------------------
    // Resultados
    // ------------------------------------------------------------------

    static void MostrarPromediosPorEstudiante(double[] promedios)
    {
        Console.WriteLine("\n=== PROMEDIO POR ESTUDIANTE ===");
        for (int i = 0; i < promedios.Length; i++)
        {
            string estado = EstaAprobado(promedios[i]) ? "Aprobado" : "Reprobado";
            Console.WriteLine($"Estudiante {i + 1}: {promedios[i]:F2} - {estado}");
        }
    }

    static void MostrarMejorEstudiante(double[] promedios)
    {
        int indiceMejor = 0;
        for (int i = 1; i < promedios.Length; i++)
        {
            if (promedios[i] > promedios[indiceMejor])
                indiceMejor = i;
        }

        Console.WriteLine($"\nMejor promedio: estudiante {indiceMejor + 1} ({promedios[indiceMejor]:F2})");
    }

    static void MostrarAprobadosYReprobados(double[] promedios)
    {
        int aprobados = 0;
        int reprobados = 0;

        for (int i = 0; i < promedios.Length; i++)
        {
            if (EstaAprobado(promedios[i]))
                aprobados++;
            else
                reprobados++;
        }

        Console.WriteLine($"Aprobados: {aprobados}");
        Console.WriteLine($"Reprobados: {reprobados}");
    }

    /// <summary>
    /// Promedio de cada columna (corte). Aquí el ciclo externo recorre las
    /// columnas y el interno las filas, al revés que en el promedio por estudiante.
    /// </summary>
    static void MostrarPromediosPorCorte(double[,] notas)
    {
        Console.WriteLine("\n=== PROMEDIO POR CORTE ===");
        int filas = notas.GetLength(0);

        for (int j = 0; j < notas.GetLength(1); j++)
        {
            double suma = 0; // se reinicia en cada columna
            for (int i = 0; i < filas; i++)
                suma += notas[i, j];

            Console.WriteLine($"Corte {j + 1}: {suma / filas:F2}");
        }
    }
}

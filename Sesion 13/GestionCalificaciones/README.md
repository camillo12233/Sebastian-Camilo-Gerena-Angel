# Gestión de calificaciones con matrices en C#

Actividad práctica de **Estructuras de Datos I** (tema: *Matrices en C#*).

Programa de consola que almacena las calificaciones de **5 estudiantes en 3 cortes académicos** usando una matriz `double[,]` de 5 × 3, y procesa los datos con ciclos `for` anidados.

- **Autor:** _escribe aquí tu nombre_
- **Curso:** Estructuras de Datos I

## Requerimientos que cubre

| # | Requerimiento | Dónde está en el código |
|---|---------------|-------------------------|
| 1 | Solicitar las calificaciones por teclado | `LeerNotas` |
| 2 | Validar que sean números entre 0 y 5 | `LeerNota` (`double.TryParse` + rango) |
| 3 | Mostrar la matriz completa | `MostrarMatriz` |
| 4 | Promedio de cada estudiante | `CalcularPromediosPorEstudiante` |
| 5 | Estudiante con el promedio más alto | `MostrarMejorEstudiante` |
| 6 | Promedio general del grupo | `CalcularPromedioGeneral` |
| 7 | Aprobados y reprobados (aprueba con ≥ 3,0) | `MostrarAprobadosYReprobados` |
| 8 | Promedio de cada corte | `MostrarPromediosPorCorte` |

Los tres cortes tienen el mismo peso. La validación acepta tanto punto como coma decimal (`3.5` o `3,5`).

## Cómo ejecutarlo

Requiere el [SDK de .NET](https://dotnet.microsoft.com/download) (el proyecto apunta a .NET 10; si tienes otra versión, cambia `TargetFramework` en `GestionCalificaciones.csproj`).

```bash
git clone <URL-de-tu-repositorio>
cd GestionCalificaciones
dotnet run
```

## Datos de prueba

| Estudiante | Corte 1 | Corte 2 | Corte 3 |
|:----------:|:-------:|:-------:|:-------:|
| 1 | 4.2 | 3.8 | 4.5 |
| 2 | 3.5 | 4.1 | 3.9 |
| 3 | 2.5 | 3.0 | 2.8 |
| 4 | 4.8 | 4.5 | 4.7 |
| 5 | 3.2 | 3.6 | 4.0 |

## Resultado esperado con esos datos

Resultado calculado a partir de los datos de prueba (en un equipo con configuración regional de Colombia el separador decimal se muestra como coma):

```text
=== MATRIZ DE CALIFICACIONES ===
Estudiante     Corte 1   Corte 2   Corte 3
1                 4,20      3,80      4,50
2                 3,50      4,10      3,90
3                 2,50      3,00      2,80
4                 4,80      4,50      4,70
5                 3,20      3,60      4,00

=== PROMEDIO POR ESTUDIANTE ===
Estudiante 1: 4,17 - Aprobado
Estudiante 2: 3,83 - Aprobado
Estudiante 3: 2,77 - Reprobado
Estudiante 4: 4,67 - Aprobado
Estudiante 5: 3,60 - Aprobado

Mejor promedio: estudiante 4 (4,67)

Promedio general del grupo: 3,81
Aprobados: 4
Reprobados: 1

=== PROMEDIO POR CORTE ===
Corte 1: 3,64
Corte 2: 3,80
Corte 3: 3,98
```

## Estructura del repositorio

```text
GestionCalificaciones/
├── Program.cs                    # Código fuente
├── GestionCalificaciones.csproj  # Proyecto de .NET
├── README.md
├── .gitignore
└── docs/
    └── respuestas_evaluacion.md  # Respuestas de la evaluación rápida del documento
```

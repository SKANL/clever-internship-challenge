# Clever Internship Challenge

Implementación en C# de consola para resolver los tres desafíos del documento base: suma de dígitos, validación de palíndromos y ordenamiento ascendente con algoritmo propio.

La solución prioriza claridad, separación de responsabilidades y una experiencia de ejecución simple para quien evalúe la entrega.

## Contenido

- `Suma de dígitos`: calcula la suma de los dígitos de un entero.
- `Palíndromos`: verifica si una cadena se lee igual de izquierda a derecha que de derecha a izquierda.
- `Ordenamiento`: ordena una lista de enteros sin usar funciones nativas de ordenamiento.

## Decisiones de diseño

- Cada desafío está aislado en su propia clase dentro de `Challenges`.
- La aplicación de consola se coordina desde una capa dedicada en `App`.
- La lógica principal de cada reto es reutilizable y fácil de probar.
- La salida de consola usa colores para mejorar la lectura sin afectar el comportamiento.
- Existe una suite de pruebas separada por nivel: unitarias, integración, funcionales, extremo a extremo y humo.

## Estructura

```text
.
├── App/
│   ├── CleverApp.cs
│   └── ConsoleTheme.cs
├── Challenges/
│   ├── DigitSumChallenge.cs
│   ├── IChallenge.cs
│   ├── IntegerSortChallenge.cs
│   └── PalindromeChallenge.cs
├── desafioClever.Tests/Test
│   ├── E2E/
│   ├── Functional/
│   ├── Integration/
│   ├── Smoke/
│   ├── TestSupport/
│   └── Unit/
├── Program.cs
└── Desafío Clever Internship.md
```

## Requisitos

- .NET 10 SDK

## Cómo ejecutar

### Menú interactivo

```bash
dotnet run
```

### Ejecutar un desafío específico

```bash
dotnet run -- digits
dotnet run -- palindrome
dotnet run -- sort
dotnet run -- all
```

También puedes usar `1`, `2` o `3` como alias de cada desafío.

## Ejemplos

### Suma de dígitos

- Entrada: `12345`
- Salida: `15`

### Palíndromos

- Entrada: `aabaa`
- Salida: `true`

### Ordenamiento

- Entrada: `5, -2, 10, 0, 3, -7`
- Salida: `[-7, -2, 0, 3, 5, 10]`

## Pruebas

La solución incluye pruebas que buscan romper el comportamiento en distintos niveles:

- Unitarias: validan la lógica pura de cada desafío.
- Integración: verifican la coordinación entre la aplicación y los desafíos.
- Funcionales: recorren flujos completos de consola con entradas reales.
- Extremo a extremo: ejecutan el programa como lo haría una persona usuaria.
- Humo: confirman que la app arranca y resuelve un caso básico.

Ejecutar toda la suite:

```bash
dotnet test
```

## Observaciones

- El ordenamiento se implementa con un algoritmo propio para cumplir la restricción del reto.
- La salida de consola mantiene una experiencia limpia, pero la lógica no depende del color para funcionar.
- El proyecto de pruebas vive dentro del repositorio, pero sus binarios y artefactos generados se excluyen con `.gitignore`.

## Licencia

Este repositorio se comparte como entrega técnica para revisión.

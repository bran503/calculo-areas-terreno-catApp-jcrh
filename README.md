# Cálculo de Áreas de Terreno — CATApp

Aplicación de escritorio desarrollada en **C# (Windows Forms, .NET Framework 4.7.2)** para calcular el área de terrenos de distintas formas geométricas, mostrando además un dibujo a escala del terreno sobre un plano cartesiano.

Proyecto académico de la **Universidad Católica de El Salvador (UNICAES)** — Facultad de Ingeniería y Arquitectura, asignatura PDP.

**Autor:** Juan Carlos Rodríguez Hernández

## Funcionalidades

- **Terreno rectangular:** calcula el área a partir del ancho y el largo.
- **Terreno triangular:** calcula el área a partir de la base y la altura.
- **Terreno irregular (polígono):** calcula el área y el perímetro a partir de una lista de coordenadas `x,y` (una por línea), usando la fórmula del polígono (shoelace).
- **Dibujo a escala** del terreno en un plano cartesiano con cuadrícula.
- **Ventana "Acerca de"** con información del proyecto.
- Interfaz MDI (formularios hijos dentro de una ventana principal con menú).

## Estructura del proyecto

```
calculo-areas-terreno-catApp-jcrh/
├── Program.cs                      # Punto de entrada
├── frmPpal.cs                      # Ventana principal (contenedor MDI + menú)
├── frmRectangulo.cs                # Cálculo de terreno rectangular
├── frmTrianguloRec.cs              # Cálculo de terreno triangular
├── frmPoligonIrregular.cs          # Cálculo de polígono irregular
├── frmAcerca.cs                    # Ventana "Acerca de"
├── utilidades.cs                   # Dibujo del plano cartesiano y utilidades
├── logo.png                        # Recurso embebido (logo)
├── Properties/AssemblyInfo.cs
└── calculo-areas-terreno-catApp-jcrh.sln
```

## Requisitos

- Windows
- Visual Studio 2017 o superior (o MSBuild)
- .NET Framework 4.7.2

## Cómo compilar y ejecutar

1. Clona el repositorio:
   ```bash
   git clone <URL-del-repositorio>
   ```
2. Abre `calculo-areas-terreno-catApp-jcrh/calculo-areas-terreno-catApp-jcrh.sln` en Visual Studio.
3. Compila con `Ctrl + Shift + B` y ejecuta con `F5`.

También puedes compilar desde la línea de comandos:

```bash
msbuild calculo-areas-terreno-catApp-jcrh/calculo-areas-terreno-catApp-jcrh.sln /p:Configuration=Release
```

## Formato de coordenadas (polígono irregular)

Cada línea del cuadro de texto representa un vértice con el formato `x,y`:

```
4,2
2,14
4,22
18,20
18,2
```

## Licencia

Proyecto con fines educativos.

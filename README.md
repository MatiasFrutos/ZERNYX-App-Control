# ZERNYX App Control

ZERNYX App Control es una herramienta de escritorio desarrollada en C# WinForms para visualizar aplicaciones instaladas en Windows y ejecutar acciones rápidas sobre ellas, como iniciar, cerrar, reiniciar o abrir su ubicación.

La herramienta está pensada para soporte técnico, mantenimiento, diagnóstico rápido y administración básica de aplicaciones en equipos Windows.

============================================================
VISTA GENERAL
============================================================

ZERNYX App Control permite:

- Listar aplicaciones instaladas en el equipo.
- Detectar ejecutables asociados cuando están disponibles.
- Ver si una aplicación se encuentra activa o detenida.
- Iniciar aplicaciones desde la interfaz.
- Cerrar procesos relacionados.
- Reiniciar aplicaciones.
- Abrir la carpeta de instalación o ubicación detectada.
- Buscar aplicaciones por nombre, editor, versión o ruta.
- Filtrar solo aplicaciones con ejecutable detectado.
- Visualizar métricas rápidas:
  - Total de aplicaciones.
  - Aplicaciones activas.
  - Aplicaciones detenidas.
  - Aplicaciones con ejecutable válido.

============================================================
TECNOLOGÍAS UTILIZADAS
============================================================

Lenguaje: C#
Framework: .NET 8
Interfaz: Windows Forms
Sistema operativo objetivo: Windows
Dependencias externas: Ninguna

============================================================
ESTRUCTURA DEL PROYECTO
============================================================

ZERNYX-App-Control/
│
├─ ZERNYX-App-Control.csproj
├─ Program.cs
├─ MainForm.cs
└─ README.md

============================================================
REQUISITOS
============================================================

Para ejecutar o compilar el proyecto necesitás tener instalado:

- Windows 10 o superior.
- .NET SDK 8 o superior.
- Visual Studio 2022, Visual Studio Code o terminal PowerShell.

Verificar versión de .NET:

dotnet --version

============================================================
INSTALACIÓN Y EJECUCIÓN
============================================================

Entrar a la carpeta del proyecto:

cd ZERNYX-App-Control

Restaurar dependencias:

dotnet restore

Compilar:

dotnet build

Ejecutar:

dotnet run

También podés correr todo junto:

dotnet clean
dotnet restore
dotnet build
dotnet run

============================================================
GENERAR EJECUTABLE .EXE
============================================================

Para generar una versión final en un solo archivo ejecutable:

dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

El ejecutable se genera en:

bin\Release\net8.0-windows\win-x64\publish\

============================================================
EJECUTAR COMO ADMINISTRADOR
============================================================

Algunas aplicaciones o procesos protegidos pueden requerir permisos elevados para cerrarse correctamente.

Desde PowerShell, ejecutar como administrador:

Start-Process ".\bin\Release\net8.0-windows\win-x64\publish\ZERNYX App Control.exe" -Verb RunAs

Si el ejecutable tiene otro nombre, reemplazarlo por el nombre real generado en la carpeta publish.

============================================================
FUNCIONALIDADES PRINCIPALES
============================================================

1. LISTADO DE APLICACIONES

La herramienta lee aplicaciones instaladas desde el Registro de Windows.

Ubicaciones principales:

HKEY_LOCAL_MACHINE
HKEY_CURRENT_USER

Rutas utilizadas:

SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall
SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall

------------------------------------------------------------

2. BUSCADOR

Permite filtrar aplicaciones por:

- Nombre.
- Editor.
- Versión.
- Ruta del ejecutable.
- Ubicación de instalación.

------------------------------------------------------------

3. INICIAR APLICACIÓN

Cuando se detecta un ejecutable válido, el botón Iniciar aplicación abre el programa seleccionado.

------------------------------------------------------------

4. CERRAR APLICACIÓN

El botón Cerrar aplicación intenta cerrar procesos relacionados con la aplicación seleccionada.

Primero intenta un cierre normal usando la ventana principal del proceso.

Si no responde, intenta finalizar el proceso.

Algunas aplicaciones protegidas pueden requerir permisos de administrador.

------------------------------------------------------------

5. REINICIAR APLICACIÓN

El botón Reiniciar aplicación realiza el siguiente flujo:

1. Detecta el proceso asociado.
2. Intenta cerrarlo.
3. Espera brevemente.
4. Vuelve a iniciar el ejecutable detectado.

------------------------------------------------------------

6. ABRIR UBICACIÓN

Abre la carpeta donde se encuentra el ejecutable o la ubicación de instalación detectada.

============================================================
LIMITACIONES CONOCIDAS
============================================================

Algunas aplicaciones pueden no mostrar un ejecutable directo porque:

- Fueron instaladas desde Microsoft Store.
- No registran correctamente la ruta de instalación.
- Usan lanzadores internos.
- El Registro de Windows no informa el DisplayIcon o InstallLocation.
- El proceso requiere permisos elevados.
- Son servicios o componentes internos de Windows.

En esos casos, la herramienta puede listar la aplicación, pero no iniciar, cerrar o reiniciar correctamente.

============================================================
RECOMENDACIÓN DE USO
============================================================

Para obtener mejores resultados:

Ejecutar ZERNYX App Control como administrador.

Esto permite tener mayor visibilidad y control sobre procesos protegidos.

============================================================
ARCHIVOS PRINCIPALES
============================================================

Program.cs

Contiene el punto de entrada de la aplicación.

------------------------------------------------------------

MainForm.cs

Contiene:

- Construcción visual de la interfaz.
- Sidebar de acciones.
- Buscador.
- Cards de métricas.
- Tabla de aplicaciones.
- Lectura del Registro.
- Control de procesos.
- Lógica para iniciar, cerrar, reiniciar y abrir ubicación.

------------------------------------------------------------

ZERNYX-App-Control.csproj

Archivo de configuración del proyecto .NET.

Debe tener una configuración similar a:

<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>

</Project>

============================================================
COMPILACIÓN LIMPIA
============================================================

Si el proyecto presenta errores por caché o compilaciones anteriores, correr:

dotnet clean
dotnet restore
dotnet build
dotnet run

============================================================
PUBLICACIÓN PARA WINDOWS X64
============================================================

Comando recomendado:

dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

Ruta de salida:

bin\Release\net8.0-windows\win-x64\publish\

============================================================
POSIBLES MEJORAS FUTURAS
============================================================

- Agregar íconos reales de aplicaciones.
- Exportar listado a CSV.
- Exportar reporte técnico en TXT o PDF.
- Agregar modo oscuro/claro seleccionable.
- Agregar historial de acciones.
- Agregar búsqueda avanzada.
- Agregar botón para desinstalar aplicación.
- Agregar detección de servicios Windows.
- Agregar inicio automático de apps favoritas.
- Agregar monitoreo en tiempo real.
- Agregar logs técnicos.
- Agregar instalador .msi.
- Agregar firma digital del ejecutable.
- Agregar panel de favoritos.
- Agregar agrupación por editor.
- Agregar control de servicios asociados.
- Agregar exportación de inventario técnico.

============================================================
SEGURIDAD
============================================================

Esta herramienta trabaja localmente en el equipo del usuario.

No envía información a internet.
No utiliza servidores externos.
No requiere base de datos.
No almacena credenciales.
No modifica el Registro de Windows.
No desinstala aplicaciones.
No ejecuta acciones automáticas sin intervención del usuario.

Las acciones de cierre o reinicio se ejecutan únicamente sobre la aplicación seleccionada por el usuario.

============================================================
USO RECOMENDADO EN SOPORTE TÉCNICO
============================================================

Casos de uso:

- Diagnóstico rápido de aplicaciones instaladas.
- Verificación de software activo.
- Reinicio rápido de aplicaciones bloqueadas.
- Apertura rápida de carpetas de instalación.
- Revisión de aplicaciones con ejecutable detectado.
- Apoyo en tareas de mantenimiento preventivo.
- Inventario básico de software en equipos Windows.

============================================================
NOTAS TÉCNICAS
============================================================

La detección de aplicaciones depende de la información registrada por Windows.

No todas las aplicaciones publican correctamente:

- DisplayName
- DisplayVersion
- Publisher
- InstallLocation
- DisplayIcon

Por ese motivo, algunas aplicaciones pueden aparecer sin ruta ejecutable.

La detección del proceso se basa principalmente en:

- Ruta del ejecutable.
- Nombre del proceso asociado al archivo .exe.

En procesos protegidos, Windows puede bloquear el acceso a MainModule o impedir el cierre si la herramienta no se ejecuta como administrador.

============================================================
AUTOR
============================================================

Desarrollo realizado por:

Matías Isaac Frutos Gonzales
ZERNYX

============================================================
NOMBRE DEL PROYECTO
============================================================

ZERNYX App Control

Herramienta técnica de escritorio para administración rápida de aplicaciones instaladas en Windows.

============================================================
LICENCIA
============================================================

Proyecto creado con fines técnicos, educativos y de soporte operativo.

Puede adaptarse, modificarse y ampliarse según necesidades internas o comerciales.

============================================================
ESTADO DEL PROYECTO
============================================================

Versión inicial funcional.

Estado: estable para pruebas locales y uso técnico básico.

============================================================
COMANDOS RÁPIDOS
============================================================

Crear proyecto WinForms:

dotnet new winforms -n ZERNYX-App-Control

Entrar al proyecto:

cd ZERNYX-App-Control

Restaurar:

dotnet restore

Compilar:

dotnet build

Ejecutar:

dotnet run

Publicar EXE:

dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

Ejecutar EXE como administrador:

Start-Process ".\bin\Release\net8.0-windows\win-x64\publish\ZERNYX App Control.exe" -Verb RunAs

============================================================
FIN DEL README
============================================================
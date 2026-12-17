# Control de empleados

Aplicación de escritorio en C# con Windows Forms, Entity Framework Core 8 y SQLite. Permite organizar departamentos y empleados, registrar entradas, salidas y ausencias, y generar un reporte mensual exportable a CSV.

## Abrir en Visual Studio

1. En Windows, descarga el código desde **Code → Download ZIP** y extrae la carpeta completa. También puedes clonar el repositorio.
2. Abre **ControlEmpleados.sln** en Visual Studio 2022, versión 17.8 o superior, con la carga de trabajo **Desarrollo de escritorio de .NET** y el SDK de .NET 8.
3. Espera la restauración de los paquetes NuGet. La primera vez necesitas conexión a Internet.
4. En el Explorador de soluciones, selecciona **ControlEmpleados** como proyecto de inicio. Presiona **F5**.

La primera ejecución crea automáticamente la base de datos en `%LOCALAPPDATA%\ControlEmpleados\asistencia.db`. El sistema incluye tres departamentos, cinco empleados ficticios y veinte registros de ejemplo. Los ejemplos se cargan una sola vez. SQLite funciona en la misma computadora, sin instalar SQL Server ni configurar credenciales.

## Uso de los formularios

El formulario principal tiene cuatro pestañas de Windows Forms. En **Asistencia** y **Reporte mensual** se conserva el mes, el año y el empleado al cambiar de pestaña. En **Empleados** y **Departamentos** puedes buscar un registro y abrirlo con doble clic. Cada ventana de edición tiene los botones **Guardar** y **Cancelar**.

## Prueba guiada

1. En **Departamentos**, crea el área «Logística». En **Empleados**, registra una persona con el código «EMP-006» y asígnala a esa área.
2. En **Asistencia**, selecciona **Registrar asistencia**. Elige a la persona recién creada, la fecha de hoy, el estado **Presente** y una entrada a las 08:00. Guarda sin marcar la salida.
3. Haz doble clic en la fila, marca **Registrar salida**, indica las 16:00 y guarda. La entrada y la salida pertenecen al mismo registro.
4. Abre **Reporte mensual**, selecciona el mes, el año y la persona. El resultado esperado es un día asistido y 08:00 horas. Usa **Exportar CSV** para abrir el informe en una hoja de cálculo. Si Excel muestra una sola columna, importa el archivo como UTF-8 con punto y coma como separador.
5. Para probar la eliminación de esos datos de práctica, elimina primero la asistencia, después el empleado y por último el departamento.

Para una prueba rápida también puedes registrar la asistencia de **Valeria Paz (EMP-005)**, que comienza sin registros.

## Funciones y relaciones

| Tabla | Operaciones | Validación |
| --- | --- | --- |
| Departamentos | Crear, consultar, buscar, editar y eliminar áreas | Nombre único. Las áreas con empleados asignados no se pueden eliminar. |
| Empleados | Crear, consultar, buscar, editar y eliminar empleados | Identificación única y departamento obligatorio. Se protege el historial de asistencia. |
| Asistencia | Registrar, consultar, editar y eliminar marcaciones | Un registro por persona y fecha. La salida debe ser posterior a la entrada. |

Cada departamento puede tener varios empleados. Cada empleado puede tener varios registros de asistencia. Las claves foráneas y los índices únicos se configuran en [AsistenciaContext.cs](ControlEmpleados.Core/Datos/AsistenciaContext.cs).

## Cálculo mensual

- El reporte se filtra por mes, año y, opcionalmente, empleado. Muestra el departamento actual de la persona.
- El estado se selecciona al registrar la jornada. **Presente** y **Atraso** suman un día asistido. **Ausente** y **Justificado** no llevan horas.
- Las horas son la suma de los intervalos completos entre la entrada y la salida del mismo día. Una jornada sin salida queda pendiente. El modelo admite una jornada por día y no descuenta pausas.
- Solo se cuentan las faltas registradas expresamente. Quienes no tienen registros aparecen con cero días. Los datos de ejemplo corresponden al día de creación y a los cuatro días anteriores, que pueden pertenecer al mes previo.
- El CSV incluye el periodo, las cantidades por estado, los días asistidos, las salidas pendientes, las horas y el total en minutos.

## Organización del código

| Proyecto | Responsabilidad |
| --- | --- |
| [ControlEmpleados](ControlEmpleados) | Inicio de la aplicación, formulario principal, controles y eventos de los tres formularios de edición. |
| [ControlEmpleados.Core](ControlEmpleados.Core) | Entidades, contexto de EF Core, validaciones, operaciones CRUD y generación del reporte. |
| [Pruebas](Pruebas) | Verificaciones del funcionamiento con bases SQLite temporales independientes de los datos del usuario. |

Los formularios están en la carpeta **ControlEmpleados/Formularios**. Para revisar su diseño, selecciona el archivo del formulario en Visual Studio y presiona **Mayús + F7**.

## Verificación desde la terminal

Desde la carpeta de la solución, con el SDK de .NET 8 instalado, ejecuta lo siguiente.

```sh
dotnet build ControlEmpleados.sln -c Release
dotnet run --project Pruebas/Pruebas.csproj -c Release
```

El programa de pruebas realiza 29 verificaciones. Entre ellas están los cambios en las tres tablas, la prevención de duplicados, las fechas de cierre de mes, el cálculo de horas y la exportación. Los archivos de prueba se eliminan al finalizar.

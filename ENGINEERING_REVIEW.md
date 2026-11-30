# ENGINEERING REVIEW — NEXUS

**Estudiante:** Andres Martinez Chura  
**Proyecto:** NEXUS Training System  
**Fecha:** 30/11/2026  
**Modalidad:** Individual

## 1. MISIÓN 01 — Technical Assessment

NEXUS es un videojuego de exploración, combate y supervivencia en 2D, desarrollado mediante C#, Windows Forms, .NET 8 y SQL Server.

### 1.1. Lógica de programación

**Archivo:** `juego2d.cs`  
**Método:** `VerificarMision()`  
**Ubicación:** Líneas 444-458.

```csharp
private void VerificarMision()
{
    if (misionCompletada || enemigos.Count == 0)
        return;

    foreach (Enemigo2D enemigo in enemigos)
    {
        if (enemigo.Datos.Salud > 0)
            return;
    }

    if (jugadorX >= anchoMundo - 150)
    {
        misionCompletada = true;
        cadete.Experiencia += 100;
```

**Explicación:** Este fragmento verifica que todos los enemigos hayan sido derrotados y que el jugador alcance el final del escenario.

**Importancia:** Permite establecer condiciones para completar una misión y recompensar al jugador con experiencia.

### 1.2. Arreglos y colecciones

**Archivo:** `partidasSQL.cs`  
**Método:** `GuardarPartida()`  
**Ubicación:** Líneas 99-107.

```csharp
Dictionary<string, int> objetos = new();

foreach (string objeto in cadete.Inventario)
{
    if (objetos.ContainsKey(objeto))
        objetos[objeto]++;
    else
        objetos[objeto] = 1;
}
```

**Explicación:** Utiliza un diccionario para agrupar los objetos del inventario y contar cuántas unidades existen de cada uno.

**Importancia:** Facilita la organización y almacenamiento del inventario en SQL Server.

### 1.3. Programación orientada a objetos

**Archivo:** `Program.cs`  
**Ubicación:** Líneas 16-38.

```csharp
public abstract class Personaje
{
    public string Nombre { get; protected set; }
    public int Salud { get; set; }
    public int SaludMaxima { get; protected set; }

    public Personaje(string nombre, int salud)
    {
        Nombre = nombre;
        Salud = salud;
        SaludMaxima = salud;
    }

    public abstract int EjecutarAtaqueEnemigo();
}

public class Cadete : Personaje
{
    public int Edad { get; private set; }
    public int Energia { get; set; }
    public int Estabilidad { get; set; }
    public int Experiencia { get; set; }
```

**Explicación:** La clase abstracta Personaje define atributos y comportamientos comunes. La clase Cadete hereda estas características y agrega atributos propios.

**Importancia:** Permite reutilizar código y aplicar conceptos de abstracción, encapsulamiento, herencia y polimorfismo.

### 1.4. Formularios y eventos Windows Forms

**Archivo:** `juego2d.cs`  
**Ubicación:** Líneas 379-404.

```csharp
btnGuardar.Click += (s, e) =>
{
    reloj.Stop();

    izquierda = false;
    derecha = false;

    try
    {
        PartidaSQL.GuardarPartida(
            cadete,
            nombreMundo,
            semillaMundo,
            jugadorX,
            jugadorY,
            enemigos,
            misionCompletada
        );

        MessageBox.Show(
            "¡Partida guardada correctamente!",
            "NEXUS",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
```

**Explicación:** Cuando el usuario presiona el botón de guardar, se detiene temporalmente el juego y se ejecuta el método encargado de almacenar la partida.

**Importancia:** Permite que el usuario interactúe con el sistema de persistencia mediante la interfaz gráfica.

### 1.5. Integración de C# con SQL Server

**Archivo:** `partidasSQL.cs`  
**Método:** `CargarPartida()`  
**Ubicación:** Líneas 223-246.

```csharp
public static DataTable CargarPartida(int id)
{
    using SqlConnection conexion = ObtenerConexion();

    conexion.Open();

    string consulta = @"
        SELECT * FROM dbo.Partidas
        WHERE Id = @Id";

    using SqlCommand comando =
        new SqlCommand(consulta, conexion);

    comando.Parameters.AddWithValue("@Id", id);

    using SqlDataAdapter adaptador =
        new SqlDataAdapter(comando);

    DataTable tabla = new DataTable();

    adaptador.Fill(tabla);

    return tabla;
}
```

**Explicación:** Establece una conexión con SQL Server y recupera la información de una partida mediante su identificador.

**Importancia:** Permite recuperar el progreso del jugador y continuar una partida guardada anteriormente.

### Resultado de la misión 01

Los cinco conocimientos solicitados se encuentran implementados en el código fuente del proyecto.

Los fragmentos presentados corresponden a extractos reales del repositorio.

## 2. MISIÓN 02 — Database Assessment

### 2.1. Base de datos actual

- Motor: Microsoft SQL Server.
- Instancia configurada: SQLEXPRESS.
- Base de datos: NEXUS.
- Librería: Microsoft.Data.SqlClient.
- Script de base de datos: `sql/nexus.sql`.
- Acceso a datos: `partidasSQL.cs`.

### 2.2. Tablas existentes

| Tabla | Clave primaria | Función |
|---|---|---|
| Partidas | Id | Almacena el progreso del jugador. |
| Inventario | IdObjeto | Almacena los objetos y sus cantidades. |
| Enemigos | IdEnemigo | Registra la salud y posición de los enemigos. |
| Misiones | IdMision | Almacena el estado de la misión. |

Las tablas Inventario, Enemigos y Misiones se relacionan con Partidas mediante la clave foránea IdPartida.

### 2.3. Matriz CRUD

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| Partidas | Sí | Sí | Pendiente | Pendiente |
| Inventario | Sí | Pendiente* | Pendiente | Pendiente |
| Enemigos | Sí | Sí | Pendiente | Pendiente |
| Misiones | Sí | Sí | Pendiente | Pendiente |

**Sí:** Operación identificada en el código fuente.

**Pendiente:** Operación no implementada directamente en el código revisado.

*El inventario se recupera actualmente mediante información JSON almacenada en Partidas. Falta implementar la lectura directa desde la tabla Inventario.

### 2.4. Guardado de partidas

El método GuardarPartida registra:

- Nombre y edad del jugador.
- Salud, energía y estabilidad.
- Experiencia acumulada.
- Posición del jugador.
- Nombre y semilla del mundo.
- Inventario.
- Estado y posición de los enemigos.
- Estado de la misión.

El proceso utiliza una transacción para confirmar todas las operaciones o revertirlas si ocurre un error.

### 2.5. Recuperación de partidas

El formulario `cargarpartidas.cs` permite seleccionar una partida mediante un DataGridView.

El sistema recupera los datos almacenados y reconstruye el personaje, el escenario, los enemigos y el estado de la misión.

### 2.6. Pruebas de funcionamiento

| Prueba | Estado |
|---|---|
| Guardar una partida | Implementado; pendiente de prueba final |
| Mostrar partidas guardadas | Implementado; pendiente de prueba final |
| Continuar una partida | Implementado; pendiente de prueba final |
| Recuperar enemigos | Implementado; pendiente de prueba final |
| Recuperar estado de misión | Implementado; pendiente de prueba final |

### 2.7. Mejoras pendientes

- Implementar actualización de partidas existentes.
- Incorporar eliminación de partidas guardadas.
- Recuperar el inventario directamente desde su tabla.
- Evitar duplicación innecesaria de información.
- Implementar copias de seguridad.
- Configurar la conexión para un servidor remoto.
- Mejorar la seguridad de la conexión.
- Verificar la integridad de los datos mediante pruebas.

## 3. MISIÓN 03 — Infrastructure Request

### 3.1. Componentes que necesitan instalarse en el servidor

Se solicita una máquina virtual en Proxmox destinada a alojar SQL Server y centralizar el almacenamiento de las partidas de NEXUS.

El videojuego continuará ejecutándose en los equipos Windows de los usuarios.

### 3.2. Sistema operativo y software

| Componente | Requerimiento |
|---|---|
| Virtualización | Proxmox VE |
| Sistema operativo invitado | Windows Server 2022 |
| Motor de base de datos | SQL Server 2022 Express, propuesto |
| Administración | SQL Server Management Studio |
| Plataforma del cliente | Windows y .NET 8 Desktop Runtime |
| Comunicación | TCP/IP |

La versión exacta de SQL Server instalada actualmente deberá confirmarse antes de realizar la migración.

### 3.3. Recursos solicitados

| Recurso | Cantidad |
|---|---|
| Máquinas virtuales | 1 |
| Procesadores virtuales | 2 vCPU |
| Memoria RAM | 4 GB |
| Almacenamiento | 60 GB |
| Conexión | Red privada institucional |
| Dirección IP | Asignada por el administrador |

### 3.4. Conexión de los usuarios

El videojuego se ejecutará localmente y se comunicará con la base de datos instalada en la máquina virtual.

```text
Usuario
   |
   v
NEXUS - Windows Forms
   |
   v
Acceso a datos C#
   |
   v
Red privada TCP/IP
   |
   v
Servidor virtual Proxmox
   |
   v
SQL Server - Base de datos NEXUS
```

Se deberá configurar una nueva cadena de conexión, habilitar TCP/IP, establecer un puerto autorizado y utilizar credenciales con permisos limitados.

La base de datos no deberá exponerse directamente a Internet.

### 3.5. Justificación de los recursos

Los recursos solicitados están destinados a un entorno académico de pruebas con pocos usuarios simultáneos.

Los 2 vCPU permitirán procesar las consultas y operaciones de almacenamiento. Los 4 GB de RAM estarán destinados al sistema operativo y al motor de base de datos.

Los 60 GB de almacenamiento permitirán instalar el sistema operativo, SQL Server, sus actualizaciones y los archivos de datos.

Esta asignación es preliminar y podrá modificarse según los resultados de las pruebas de rendimiento y la autorización del docente.

### 3.6. Beneficios esperados

- Centralización de las partidas.
- Acceso a los datos desde diferentes equipos autorizados.
- Mayor facilidad de administración.
- Posibilidad de realizar copias de seguridad.
- Separación entre la aplicación y la infraestructura de almacenamiento.

## 4. Conclusión

NEXUS presenta una integración de lógica de programación, colecciones, programación orientada a objetos, interfaces gráficas y persistencia mediante SQL Server.

El proyecto cuenta con una base técnica que permite avanzar hacia pruebas de infraestructura virtualizada. Sin embargo, es necesario completar las pruebas funcionales, mejorar las operaciones CRUD y configurar adecuadamente la seguridad y las conexiones antes de una implementación externa.

## 5. Referencias

- Repositorio: https://github.com/dragon-51/nexus
- Código de lógica: `Program.cs` y `juego2d.cs`.
- Persistencia: `partidasSQL.cs` y `cargarpartidas.cs`.
- Script SQL: `sql/nexus.sql`.
- Microsoft Learn: https://learn.microsoft.com/es-es/sql/sql-server/install/hardware-and-software-requirements-for-installing-sql-server-2022

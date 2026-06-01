# UT10. PERSISTENCIA Y ORM

###### Realizado por: Alvaro Collado Garcia

## Explicacion de la aplicacion:

Esta aplicacion es un gestor de un campeonato de futbol, se desarrolla en C# y la interaccion con el usuario es por consola. 

La forma de almacenar los datos de forma persistente es mediante una base de datos **SQLite**, pero utilizando como capa intermedia **Entity Framework Core** como ORM para almacenar las entidades necesarias para esta aplicacion. Esta aplicacion es capaz de realizar las tareas un sistema CRUD.

## Apartado 1. Cuestiones conceptuales sobre persistencia y ORM

##### **1.Explica qué es una base de datos orientada a objetos y señala al menos tres características:**

Una base de datos orientada a objetos consiste en almacenar la informacion en la base de datos con el formato mas cercano posible al lenguaje de programacion orientado a objetos. 

**Caracteristicas:**

**1º Almacenamiento de objetos:**  Permite almacenar los objetos con sus campos respectivos de forma sencilla y directa, sin necesidad de trabajar con multiples variables.

**2º Uso de colecciones y estructuras compuestas:** Permiten gestionar de manera nativa  estructuras de datos compuestas y colecciones.

**3º Identidad del objeto:** A diferencia de las bases de datos relacionales estas asignan de forman predefinida un identificar unico al objeto sin necesidad de asignar claves primarias.

##### 2. Explica por que una aplicacion desarrollada con lenguaje orientado a objetos como C# puede necesitar un ORM:

Porque un ORM actua como capa intermedia entre el lenguaje orientado a objetos y una base de datos relacional. Por lo que esto es muy util por si se quieren combinar la POO y una base de datos relacional como SQLITE.

##### 3. Explica que problema intenta resolver el mapeo objeto-relacional:

 Aunque las bases de datos orientadas a objetos es una opcion muy buena, pero en cambio las bases de datos relacionales son las mas usadas y son las que mas estandarizadas estan. Por ello se creo los ORM para tener las ventajas de la programacion POO pero con bases de datos relacionales. Lo que hacen es mapear lo que viene siendo una estructura del lenguaje POO y lo adaptan a base de datos relacional. Por ejemplo una clase pasaria a ser una tabla en la base de datos, una propiedad a una columna etc.

##### 4. Indica que operaciones basicas de gestion de informacion se realizan habitualmente en un ORM y explica brevemente en que consiste cada una:

En el orm se realizan 4 operaciones basicas al igual que en el CRUD. Insertar, modificar, eliminar y recuperar.

**Insertar:** Con esta se insertan los objetos a la base de datos persistentes y se guardan los cambios.

```
 db.Equipos.Add(e);
 db.SaveChanges();
```

**Modificar**: Con esta se busca modificar las propiedades del objeto que esta en la base de datos.

```
j.Posicion = posicioNueva;
db.SaveChanges();
```

**Eliminar:** Aqui se elimina primero el objeto del conjunto y se guardan los cambios.

```
db.Jugadores.Remove(j);
db.SaveChanges();
```

**Recuperar:** Lo que se hace aqui es recuperar la informacion que se requiere mediante consultas de LINQ y se pasan al formato que se quiera, puede ser a listas, objetos etc.

```
return db.Jugadores.OrderBy(j => j.JugadorId).ToList();
```

## Apartado 2. Preparacion del entorno de trabajo

##### Proyecto creado:

![](img/2026-05-16-09-23-10-image.png)

Este proyecto se compone principalmente del program, una carpeta con la base de datos en su estado base por seguridad y una libreria de clases donde viene la mayoria de la logica.

##### Paquetes instalados:

![](img/2026-05-16-09-24-52-image.png)

Este es el paquete principal con el que se va a utilizar el orm juntos a sqlite.

##### Configuracion necesaria:

```
using Microsoft.EntityFrameworkCore;

namespace proyecto.modelo;

public class CampeonatoContext:DbContext
{
    public DbSet<Jugador> Jugadores => Set<Jugador>();
    public DbSet<Equipo> Equipos => Set<Equipo>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Campeonato.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Jugador>()
            .HasIndex(j => new { j.EquipoId, j.Dorsal }).IsUnique();
    }
}
```

Este segmento de codigo se encarga de

1º almacenar y enviar los conjuntos los objetos Jugador y Equipo.

2º usar la base de datos "Campeonato.db" mediante su cadena de conexion en formato SQLite, en caso de no existir la genera el mismo.

3º  que la combinacion de campos de equipoId y Dorsal de jugador sea unica, esto hace que no se pueda repetir un dorsal en el mismo equipo, esto es de ayuda si tenemos encuenta que un dorsal no se puede repetir en el mismo equipo.

## Apartado 3. Diseño del modelo de clases y de la persistencia

##### Definicion de las clases y sus relaciones:

###### Jugador:

```
namespace proyecto.modelo;

public class Jugador
{
    public int JugadorId { get; set; }
    public string Nombre { get; set; }
    public string Posicion { get; set; }
    public int Dorsal { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
} 
```

###### Equipo:

```
namespace proyecto.modelo;

public class Equipo
{
    public int EquipoID { get; set; }
    public string Nombre { get; set; }
    public string Ciudad { get; set; }
    public string Entrenador { get; set; }
    public bool Activo { get; set; }
    public List<Jugador> ListaJugador { get; set; } = new List<Jugador>();
}
```

La relacion que existe entre jugador y equipo es de tipo 1:N, esto significa que un equipo tiene varios jugadores pero un jugador solo tiene un equipo. Por esto mismo la proiedad de navegacion de jugador es "Equipo? equipo" con la representacion de la clave foranea "EquipoId", mientras que equipo tiene la coleccion de navegacion "List<Jugador> ListaJugador".

##### Estructura necesaria para alamacenar objetos en las base de datos:

```
using Microsoft.EntityFrameworkCore;

namespace proyecto.modelo;

public class CampeonatoContext:DbContext
{
    public DbSet<Jugador> Jugadores => Set<Jugador>();
    public DbSet<Equipo> Equipos => Set<Equipo>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Campeonato.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Jugador>()
            .HasIndex(j => new { j.EquipoId, j.Dorsal }).IsUnique();
    }
}
```

## Apartado 4. Inserccion de datos.

##### Dar de alta a equipos:

###### Salida por consola:

![](img/2026-05-16-09-59-25-image.png)

![](img/2026-05-16-10-00-43-image.png)

###### Almacenamiento en la base de datos:

![](img/2026-05-16-10-03-28-image.png)

###### Metodo encargado de su almacemaniento en la base de datos:

```
public bool CrearEquipo(Equipo e)
    {
        db.Equipos.Add(e);
        db.SaveChanges();
        return true;
    }
```

Este metodo se encarga de recibir por parametros el objeto equipo previamente validado en el menu y lo añade al conjuto de equipo, para finalmente guardar los cambios y devolver true.

##### Añadir a Jugadores a equipos creados:

###### Salida por consola:

![](img/2026-05-16-10-27-21-image.png)

![](img/2026-05-16-10-28-57-image.png)

###### Almacenamiento en la base de datos:

![](img/2026-05-16-10-29-50-image.png)

###### Metodo encargado de su insercion en la base de datos:

```
public bool CreerJugador(Jugador j)
    {

        if (j.Equipo == null)
        {
            return false;
        }
        db.Jugadores.Add(j);
        db.SaveChanges();
        return true;
    }
```

Este metodo se encarga de recibir al objeto jugador por parametros, en el caso en el que su equipo sea nulo devuelve false, porque no se pormite un jugador sin un equipo o equipo mal formado. Despues pasa a añadirlo al conjunto de jugadores, guarda los cambios y devuelve true.

## Apartado 5. Recuperacion de informacio.

##### Listado de todos los equipos:

###### Salida por consola:

![](img/2026-05-16-10-33-02-image.png)

###### Metodo encargado de generar la lista:

```
public List<Equipo> ListarEquipos()
    {
        List<Equipo> listaEquipos = db.Equipos.Include(e => e.ListaJugador.OrderBy(j=>j.JugadorId)).OrderBy(e => e.EquipoID).ToList();
        return listaEquipos;
    }
```

Este metodo genera una lista de equipos ordenada por sus id de equipo, tambien hace un include de la lista de jugadores porque lo reutilizo para listar la plantilla de todos los equipos con sus jugadores, pero para listar equipos no hace falta obtener los datos de los jugadores.

##### Listado de todos los jugadores:

###### Salida por consola:

![](img/2026-05-16-10-39-59-image.png)

###### Metodo encargado de generar la lista:

```
public List<Jugador> ListaJugadores()
    {
        return db.Jugadores.OrderBy(j => j.JugadorId).ToList();
    }
```

Este metodo genera una lista ordenada por el id de todos los jugadores con sus respectivos datos.

##### Los jugadores que pertenecen a un equipo concreto:

###### Salida por consola:

![](img/2026-05-16-10-45-51-image.png)

###### Metodo encargado de generar la lista:

```
public Equipo ListaJugadoresEquipo(int idEquipo)
    {
        Equipo? e = db.Equipos.Include(e => e.ListaJugador.OrderBy(j=>j.JugadorId)).FirstOrDefault(e => e.EquipoID == idEquipo);

        return e;
    }
```

Este metodo lo que hace es mediante una peticion de id del equipo previa, busca el equipo con ese id y lo carga junto con la lista de sus jugadores ordenada por el id de los jugadores.

##### Un jugador buscado por su nombre:

###### Salida por consola:

![](img/2026-05-16-10-51-18-image.png)

###### Metodo encargado de mostrar al jugador con los datos:

```
public bool BuscarJugador(string nombreJugador, out List<Jugador>j)
    {
        j = new List<Jugador>();
        List<Jugador>jugadoresEncontrados =  db.Jugadores.Where(j => j.Nombre == nombreJugador).Include(j=>j.Equipo).ToList();

        if (jugadoresEncontrados.Count == 0)
        {
            return false;
        }

        j = jugadoresEncontrados;
        return true;

    }
```

Este metodo se encarga de devolver un booleano para primero saber si existe ese jugador o no, mediante una lista de jugadores que tengan ese misme nombre, en el caso que esa lista este a cero devuelve directamente falso, en el caso que sea verdadero devuelve la lista mediante out List<Jugador> con los jugadores o jugador con el nombre exacto buscado. La logica sigue en el menu, aqui se encarga de si solo es devuelto un jugador como en este casto solo devuelve un listado de sus datos y los datos de su equipo enlazado por el include. Pero si hay mas de uno en la base de datos con el mismo nombre, el programa se encarga de mostrar cada uno con la opcion de salir del listado o continuar.

##### Los equipos junto con sus jugadores:

###### Salida por consola:

![](img/2026-05-16-11-04-05-image.png)

###### Metodo que se encarga de generar la lista:

```
public List<Equipo> ListarEquipos()
    {
        List<Equipo> listaEquipos = db.Equipos.Include(e => e.ListaJugador.OrderBy(j=>j.JugadorId)).OrderBy(e => e.EquipoID).ToList();
        return listaEquipos;
    }
```

En este caso reutilice el mismo metodo que el de listar equipos debido a que lo unico que los diferenciaba es que uno usaba include y el otro no. En este caso devuelve una lista ordenada por id de los equipos juntos con la lista de cada uno tambien ordenanda. El metodo a la hora de mostrarse lo que hace es mostrar uno a uno toda las plantillas de todos los equipos con la informacion del equipo y de los jugadores. Con la opcion de seguir o salir.

##### Lista de jugadores con su equipo:

###### Salida por consola:

![](img/2026-05-16-11-09-52-image.png)

###### Metodo que se encarga de generar la lista:

```
 public List<Jugador> JugadorEquipo()
    {
        return db.Jugadores.Include(j=>j.Equipo).OrderBy(j2=>j2.JugadorId).ToList();
    }
```

Este metodo se encarga de devolver una lista de jugadores ordenados por id, junto al equipo al que pertenecen con su nombre e id.

## Apartado 6. Modificacion y borrado.

##### Modificar ciudad de un equipo:

###### Salida por consola:

![](img/2026-05-16-11-19-54-image.png)

###### Cambio reflejado en la base de datos:

![](img/2026-05-16-11-21-27-image.png)

###### Metodo para modificar la ciudad de un equipo:

```
public bool CambiarCiudad(int idEquipo, string ciudadNueva, out string mensaje)
    {
        Equipo? e = db.Equipos.FirstOrDefault(e=>e.EquipoID==idEquipo);
        if (e == null)
        {
            mensaje = "No existe el equipo indicado";
            return false;
        }

        e.Ciudad = ciudadNueva;
        db.SaveChanges();
        mensaje = "Cambios guardados correctamente";
        return true;
    }
```

Este metodo lo que hace es primero mediante una peticion del id del equipo busca y obtiene el equipo, en el caso de no encontrorlo devuelve false, entonces en el caso de que si lo encuentre mediante la propiedad de e.Ciudad le ponemos la nueva, hacemos un savechanges para que se guarden los cambios y devolvemos un booleano true y un mensaje de confirmacion.

##### Modificar dorsal de un jugador:

###### Salida por consola:

![](img/2026-05-16-11-45-56-image.png)

###### Cambio reflejado en la base de datos:

![](img/2026-05-16-11-46-30-image.png)

###### Metodo encargado de modificar dorsal de un jugador:

```
public bool CambiarDorsal(int idJugador,int idEquipo, int dorsalNuevo,out string mensaje)
    {
        mensaje = "";
        if (!DorsalLibreEquipo(dorsalNuevo, idEquipo))
        {
            mensaje = $"El dorsal esta siendo ocupado";
            return false;
        }
        Jugador? j = db.Jugadores.FirstOrDefault(j=>j.JugadorId==idJugador && j.EquipoId==idEquipo);

        if (j == null)
        {
            mensaje = "No existe el jugador indicado en el equipo indicado";
            return false;
        }
        j.Dorsal = dorsalNuevo;
        db.SaveChanges();
        mensaje = "Cambios guardados correctamente";
        return true;
    }
```

Este metodo se encarga de cambiar el dorsal del jugador, para esto previamente hay que introducir el id del equipo y del jugador, para saber si el jugador existe en el equipo indicado por el usuario o no, esta comprobacion se hace desde el menu pero tambien para mayor seguridad tambien la hacemos en el mismo metodo. Para entender este metodo, hay que previamente crear una lista con todos los dorsales del equipo.

```
 private List<int> ListarDorsalesEquipo(int idEquipo)
    {
        List<int>dorsales= db.Jugadores.Where(j=>j.EquipoId==idEquipo).Select(j=>j.Dorsal).ToList();
        return dorsales;
    }
```

A partir de esta lista creamos un metodo que la recorra en busca del dorsal nuevo que queremos poner, en el caso de encontrarlo devolvemos false y si no lo encuentra true.

```
public bool DorsalLibreEquipo(int dorsal, int idEquipo)
    {
        List<int> dorsales = ListarDorsalesEquipo(idEquipo);
        bool libre = !dorsales.Contains(dorsal);
        return libre;
    }
```

Con esto ya explicado ya tenemos claro que en el metodo de cambiar dorsales se comprueba si el dorsal nuevo que pide el usuario esta cogido o no, en el caso de que este ocupado el metodo devuelve false con un mensaje indicativo, pero si esta libre procedemos a cambiar el dorsal mediante la propiedad Dorsal, guardamos los cambios y devolvemos true con un mensaje de confirmacion.

##### Modificar posicion de un jugador:

###### Salida por consola:

![](img/2026-05-16-12-01-38-image.png)

###### Cambio reflejado en la base de datos:

![](img/2026-05-16-12-02-08-image.png)

###### Metodo para modificar la posicion de un jugador:

```
public bool CambiarPosicion(int idJugador,int idEquipo, string posicioNueva,out string mensaje)
    {
        mensaje = "";
        Jugador? j = db.Jugadores.FirstOrDefault(j=>j.EquipoId==idEquipo && j.JugadorId==idJugador);
        if (j == null)
        {
            mensaje = "No existe el jugador indicado en el equipo indicado";
            return false;
        }
        j.Posicion = posicioNueva;
        db.SaveChanges();
        mensaje = "Cambios guardados correctamente";
        return true;
    }
```

Este metodo comprueba previamente si existe ese jugador en el equipo indicado, en el caso de que no exista se devuelve un false y un mensaje indicandolo. En el caso de que exista se cambia la posicion y se guarda los cambion con savechanges. Por ultimo se devuelve un true con un mensaje indicandolo.

##### Eliminar un jugador de la base de datos:

###### Salida por consola:

![](img/2026-05-16-12-13-36-image.png)

###### Cambio reflejado en la base de datos:

![](img/2026-05-16-12-14-12-image.png)

###### Metodo encargado de eliminar jugadores de la base de datos:

```
public bool EliminarJugador(int idJugador, out string mensaje)
    {
        Jugador? j = db.Jugadores.FirstOrDefault(j=>j.JugadorId==idJugador);
        if (j == null)
        {
            mensaje = "No existe el jugador indicado";
            return false;
        }
        db.Jugadores.Remove(j);
        db.SaveChanges();
        mensaje = $"El jugador {j.Nombre} se ha eliminado";
        return true;
    }
```

Este metodo se encarga de mediante el id del jugador comprobar si existe, si no existe el objeto jugador es null, si es null el metodo devuelvo false y un mensaje explicativo. pero si este jugador existe metidante el metodo de entiti se elimina este jugador, se guardan los cambio y se envia un true con un mensaje explicativo.

## Apartado7. Gestion de datos relacionados.

##### Crear Un equipo y asociarle varios jugadores:

###### 1º Creacion equipo:

![](img/2026-05-16-12-27-25-image.png)

![](img/2026-05-16-12-27-42-image.png)

###### 2º Asociarle varios jugadores:

![](img/2026-05-16-12-29-58-image.png)

![](img/2026-05-16-12-30-45-image.png)

![](img/2026-05-16-12-32-32-image.png)

![](img/2026-05-16-12-33-17-image.png)

![](img/2026-05-16-12-33-41-image.png)

##### Recuperar un equipo mostrando sus jugadores:

![](img/2026-05-16-12-34-51-image.png)

##### Añadir un nuevo jugador a un equipo existente:

![](img/2026-05-16-12-37-34-image.png)

![](img/2026-05-16-12-37-48-image.png)

##### Mostar la relacion entre ambas entidades de forma coherente:

###### 1º Cambiamos de ciudad al equipo:

![](img/2026-05-16-12-39-27-image.png)

![](img/2026-05-16-12-39-44-image.png)

###### 2º Cambiamos a un jugador de ese equipo de posicion y dorsal:

![](img/2026-05-16-12-41-01-image.png)

![](img/2026-05-16-12-41-23-image.png)

###### 3º Listar jugadores del equipo

Con esto demostramos que se añadio un nuevo jugador, se cambiaron datos del equipo y de un jugador.

![](img/2026-05-16-12-43-23-image.png)

Aqui se demuestra que ambas entidades estan relacionadas porque muestran sus cambios coherentemente.

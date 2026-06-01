using System.Text.RegularExpressions;

namespace proyecto.modelo;

public class Menus
{
    private static bool ValidarNombres(string texto)
    {
        string patron = @"^[a-zA-ZñÑ\s]+$";
        int longitudMinima = 2;
        int longitudMaxima = 20;
        if (texto.Length < longitudMinima || texto.Length > longitudMaxima)
        {
            return false;
        }
        return Regex.IsMatch(texto, patron);
    }

    private static bool ValidarInts(string texto)
    {
        if (!int.TryParse(texto, out int dorsal))
        {
            return false;
        }
        return dorsal >0;
    }

    private static bool ValidarPosicion(string texto)
    {
        List<string> posicionesValidas = new List<string>()
        {
            "portero",
            "defensa",
            "centrocampista",
            "delantero",
        };
        string textoFormateado = texto.ToLower().Trim();
        return posicionesValidas.Contains(textoFormateado);
    }

    private static void EspacioBlancos(int x, int y)
    {
        Console.SetCursorPosition(x,y);
        Console.Write(new string(' ',100));
    }

    private static void MensajePalabras(int x, int y)
    {
        Console.SetCursorPosition(x,y);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"[Solo se permiten letras y espacio]");
        Console.ResetColor();
        Console.SetCursorPosition(x,y);
        Console.ReadKey(true);
    }
    
    private static void MensajeNumerosEnteros(int x, int y)
    {
        Console.SetCursorPosition(x,y);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"[Solo se permiten numeros enteros]");
        Console.ResetColor();
        Console.SetCursorPosition(x,y);
        Console.ReadKey(true);
    }

    private static void MensajePosiciones(int x, int y)
    {
        Console.SetCursorPosition(x,y);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"[Solo se permiten las siguientes opciones: portero, defensa, centrocampista, delantero]");
        Console.ResetColor();
        Console.SetCursorPosition(x,y);
        Console.ReadKey(true);
    }
    
    
    
    
    
    
    
    private static string CampoEscrituraObligatoria(int opcion, int x,int y)
    {
        bool soloUna = false;
        bool esValido = false;
        string valor = "";
        while (!esValido)
        {
            if (opcion == 1 && !soloUna)
            {
                MensajePalabras(x,y);
                soloUna = true;
            }

            if (opcion == 2 && !soloUna)
            {
                MensajeNumerosEnteros(x,y);
                soloUna = true;
            }

            if (opcion == 3 && !soloUna)
            {
                MensajePosiciones(x,y);
                soloUna = true;
            }
            EspacioBlancos(x,y);
            Console.SetCursorPosition(x, y);
            valor = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(valor))
            {
                EspacioBlancos(x,y);
                Console.SetCursorPosition(x,y);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("no se permiten valores nulos");
                Console.ResetColor();
                Console.ReadKey(true);
                EspacioBlancos(x,y);
                continue;
            }

            if (valor == "*")
            {
                EspacioBlancos(x,y);
                Console.SetCursorPosition(0,y+1);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("OPERACION CANCELADA");
                Console.ResetColor();
                Console.ReadKey(true);
                return valor;
            }

            string valorFormateado = valor.ToLower().Trim();
            switch (opcion)
            {
                case 1:
                    esValido = ValidarNombres(valorFormateado);
                    break;
                case 2:
                    esValido = ValidarInts(valorFormateado);
                    break;
                case 3:
                    esValido = ValidarPosicion(valorFormateado);
                    break;
            }

            if (!esValido)
            {
                EspacioBlancos(x,y);
                Console.SetCursorPosition(x,y);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Valor introducido no valido. Reintente");
                Console.ResetColor();
                Console.ReadKey(true);
                EspacioBlancos(x,y);
            }
            else
            {
                valor = valorFormateado;
            }

            

        }
        return valor;
    }

    private static bool CampoEscrituraOpcional(int opcionValidacion, int x, int y, out string valor)
    {
        bool esValido = false;
        valor = "";
        string valorPrimigenio;
        if (opcionValidacion == 1)
        {
            MensajePalabras(x,y);
        }

        if (opcionValidacion == 2)
        {
            MensajeNumerosEnteros(x,y);
        }

        if (opcionValidacion == 3)
        {
            MensajePosiciones(x,y);
        }
        EspacioBlancos(x,y);
        Console.SetCursorPosition(x, y);
        valorPrimigenio = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(valorPrimigenio))
        {
            EspacioBlancos(x,y);
            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("No se realizaron cambios.");
            Console.ResetColor();
            Console.ReadKey(true);
            return false;
        }

        switch (opcionValidacion)
        {
            case 1:
                esValido = ValidarNombres(valorPrimigenio);
                break;
            case 2:
                esValido = ValidarInts(valorPrimigenio);
                break;
            case 3:
                esValido = ValidarPosicion(valorPrimigenio);
                break;
        }
        
        if (!esValido)
        {
            EspacioBlancos(x,y);
            Console.SetCursorPosition(x, y);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Formato no valido.");
            Console.ResetColor();
            Console.ReadKey(true);
            return false;
        }
        
        valor = valorPrimigenio.Trim().ToLower();
        return true;
    }
    
   
    public static void MenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine($"==========================");
        Console.WriteLine($"|{"",5}{"MENU PRINCIPAL",-19}|");
        Console.WriteLine($"==========================");
        Console.WriteLine($"|{"",1}{"1)",-3}{"Equipo",-20}|");
        Console.WriteLine($"|{"",1}{"2)",-3}{"Jugador",-20}|");
        Console.WriteLine($"|{"",1}{"3)",-3}{"Plantillas",-20}|");
        Console.WriteLine($"|{"",1}{"0)",-3}{"Salir",-20}|");
        Console.WriteLine($"==========================");
        Console.WriteLine($"|{"",1}{"OPCION:",-23}|");
        Console.WriteLine($"==========================");
        Console.SetCursorPosition(9, 8);
    }
    
    
    public static void MenuJugador(GestorDbContext gdc)
    {
        bool salir = false;
        do
        {
            Console.Clear();
            Console.WriteLine($"=========================================");
            Console.WriteLine($"|{"",12}{"MENU JUGADOR",-27}|");
            Console.WriteLine($"=========================================");
            Console.WriteLine($"|{"",1}{"1)",-3}{"Crear Jugador",-35}|");
            Console.WriteLine($"|{"",1}{"2)",-3}{"Listar jugadores",-35}|");
            Console.WriteLine($"|{"",1}{"3)",-3}{"Listar jugadores con su equipo",-35}|");
            Console.WriteLine($"|{"",1}{"4)",-3}{"Buscar jugador por nombre",-35}|");
            Console.WriteLine($"|{"",1}{"5)",-3}{"Modificar jugador",-35}|");
            Console.WriteLine($"|{"",1}{"6)",-3}{"Eliminar jugador",-35}|");
            Console.WriteLine($"|{"",1}{"0)",-3}{"Salir",-35}|");
            Console.WriteLine($"=========================================");
            Console.WriteLine($"|{"",1}{"OPCION:",-38}|");
            Console.WriteLine($"=========================================");
            Console.SetCursorPosition(10, 11);
            ConsoleKeyInfo k =  Console.ReadKey(true);
            if (!int.TryParse(k.KeyChar.ToString(), out int opcion))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Valor no valido");
                Console.ResetColor();
                Console.ReadKey(true);
                continue;
            }
            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    CrearJugador(gdc);
                    Console.Clear();
                    break;
                case 2:
                    Console.Clear();
                    ListarJugadores(gdc);
                    Console.Clear();
                    break;
                case 3:
                    Console.Clear();
                    ListarJugadorEquipo(gdc);
                    Console.Clear();
                    break;
                case 4:
                    Console.Clear();
                    BuscarJugador(gdc);
                    Console.Clear();
                    break;
                case 5:
                    Console.Clear();
                    ModificarJugador(gdc);
                    Console.Clear();
                    break;
                case 6:
                    Console.Clear();
                    EliminarJugador(gdc);
                    Console.Clear();
                    break;
                case 0:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Salir("Volver al menu principal");
                    salir = true;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Opcion no valida");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break;
            }
        } while (!salir);
    }
    
    
    
    public static void MenuEquipo(GestorDbContext gdc)
    {
        bool salir = false;
        do
        {
            
            Console.Clear();
            Console.WriteLine($"=========================================");
            Console.WriteLine($"|{"",13}{"MENU EQUIPO",-26}|");
            Console.WriteLine($"=========================================");
            Console.WriteLine($"|{"",1}{"1)",-3}{"Crear Equipo",-35}|");
            Console.WriteLine($"|{"",1}{"2)",-3}{"Listar Equipos",-35}|");
            Console.WriteLine($"|{"",1}{"3)",-3}{"Listar Equipos con sus Jugadores",-35}|");
            Console.WriteLine($"|{"",1}{"4)",-3}{"Modificar Equipo",-35}|");
            Console.WriteLine($"|{"",1}{"0)",-3}{"Salir",-35}|");
            Console.WriteLine($"=========================================");
            Console.WriteLine($"|{"",1}{"OPCION:",-38}|");
            Console.WriteLine($"=========================================");
            Console.SetCursorPosition(10, 9);
            ConsoleKeyInfo k =  Console.ReadKey(true);
            if (!int.TryParse(k.KeyChar.ToString(), out int opcion))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Valor no valida");
                Console.ResetColor();
                Console.ReadKey(true);
                continue;
            }
            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    CrearEquipo(gdc);
                    Console.Clear();
                    break;
                case 2:
                    Console.Clear();
                    ListarEquipos(gdc);
                    Console.Clear();
                    break;
                case 3:
                    Console.Clear();
                    ListarJugadoresEquipo(gdc);
                    Console.Clear();
                    break;
                case 4:
                    Console.Clear();
                    ModificarEquipo(gdc);
                    Console.Clear();
                    break;
                case 0:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Salir("Volver al menu principal");
                    salir = true;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Opcion no valida");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break;
            }
        } while (!salir);
    }

    private static void CrearJugador(GestorDbContext gdc)
    {
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.SetCursorPosition(0,1);
        Console.WriteLine("Escribe id del equipo:");
        string idEquipoTexto = CampoEscrituraObligatoria(2,23,1);
        if (idEquipoTexto == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        int idEquipo = int.Parse(idEquipoTexto);
        Equipo equipoObtenido =  gdc.ObtenerEquipo(idEquipo);
        if (equipoObtenido == null)
        {
            Console.SetCursorPosition(0,2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No se encontraron equipo");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.SetCursorPosition(0,2);
        Console.WriteLine("Escribe Nombre:");
        string nombre = CampoEscrituraObligatoria(1,16,2);
        if (nombre == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.SetCursorPosition(0,3);
        Console.WriteLine("Escribe Posicion:");
        string posicion = CampoEscrituraObligatoria(3,18,3);
        if (posicion == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.SetCursorPosition(0,4);
        Console.WriteLine("Escribe Dorsal:");
        string dorsalTexto = CampoEscrituraObligatoria(2,16,4);
        if (dorsalTexto == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        int dorsal = int.Parse(dorsalTexto);
        
        while (!gdc.DorsalLibreEquipo(dorsal, idEquipo))
        {
            Console.SetCursorPosition(16,4);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Dorsal no disponible");
            Console.ResetColor();
            Console.ReadKey(true);
            dorsalTexto = CampoEscrituraObligatoria(2,16,4);
            if (dorsalTexto == "*")
            {
                return;
            }
            dorsal = int.Parse(dorsalTexto);
            
        }
        
       
        Jugador j = new Jugador()
        {
            Nombre = nombre,
            Posicion = posicion,
            Dorsal = dorsal,
            Equipo = equipoObtenido,
        };
        Console.SetCursorPosition(0,5);
        if (gdc.CreerJugador(j))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Jugador creado correctamente");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Jugador no creado");
            Console.ResetColor();
        }
        Console.ReadKey();
        Salir("Volviendo a menu Jugador");
    }

    private static void CrearEquipo(GestorDbContext gdc)
    {
        bool activo = false;
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.SetCursorPosition(0,1);
        Console.WriteLine("Escribe Nombre:");
        string nombre = CampoEscrituraObligatoria(1,16,1);
        if (nombre == "*")
        {
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.SetCursorPosition(0,2);
        Console.WriteLine("Escribe Ciudad:");
        string ciudad = CampoEscrituraObligatoria(1,16,2);
        if (ciudad == "*")
        {
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.SetCursorPosition(0,3);
        Console.WriteLine("Escribe Entrenador:");
        string entrenador = CampoEscrituraObligatoria(1,20,3);
        if (entrenador == "*")
        {
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.SetCursorPosition(0,4);
        Console.WriteLine("El equipo esta activo?(S/N):");
        Console.SetCursorPosition(29,4);
        ConsoleKeyInfo k =  Console.ReadKey(true);
        if (k.Key == ConsoleKey.S)
        {
            activo = true;
        }

        Equipo e = new Equipo()
        {
            Nombre = nombre,
            Ciudad = ciudad,
            Entrenador = entrenador,
            Activo = activo,
        };
        Console.SetCursorPosition(0,5);
        if (gdc.CrearEquipo(e))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Equipo creado correctamente");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Equipo no creado");
            Console.ResetColor();
        }
        Console.ReadKey();
        Salir("Volviendo a menu Equipo");
    }

    private static void ListarJugadores(GestorDbContext gdc)
    {
        List<Jugador> jugadores = gdc.ListaJugadores();
        if (jugadores.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("No hay jugadores");
            Console.ResetColor();
            Console.ReadKey(true);
            return;
        }
        Console.WriteLine($"================================================================");
        Console.WriteLine($"|{"",2}{"Id",-6}|{"",2}{"Nombre",-15}|{"",2}{"Posicion",-15}|{"",2}{"Dorsal",-15}|");
        Console.WriteLine($"================================================================");
        foreach (Jugador j in jugadores)
        {
            
            Console.WriteLine($"|{"",2}{j.JugadorId,-6}|{"",2}{j.Nombre,-15}|{"",2}{j.Posicion,-15}|{"",2}{j.Dorsal,-15}|");
        }
        Console.WriteLine($"================================================================");
        Console.ReadKey();
        Salir("Volviendo a menu Jugador");
    }

    private static void ListarJugadorEquipo(GestorDbContext gdc)
    {
        List<Jugador>jugadoreEquipo = gdc.JugadorEquipo();

        if (jugadoreEquipo.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("No hay nada");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.WriteLine($"===========================================================================");
        Console.WriteLine($"|{"",2}{"Id",-6}|{"",2}{"Nombre",-25}|{"",2}{"Equipo",-25}|{"",2}{"Id",-6}|");
        Console.WriteLine($"===========================================================================");
        foreach (Jugador j in jugadoreEquipo)
        {
            string equipoNombre= j.Equipo!=null? j.Equipo.Nombre : "Sin Equipo";
            int equipoId= j.Equipo!=null? j.Equipo.EquipoID : 0;
            
            Console.WriteLine($"|{"",2}{j.JugadorId,-6}|{"",2}{j.Nombre,-25}|{"",2}{equipoNombre,-25}|{"",2}{equipoId,-6}|");
        }
        Console.WriteLine($"===========================================================================");
        Console.ReadKey();
        Salir("Volviendo a menu Jugador");
    }
    
    
    private static void ListarEquipos(GestorDbContext gdc)
    {
        List<Equipo> equipos = gdc.ListarEquipos();
        if (equipos.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("No hay equipos");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.WriteLine($"=========================================================================================================");
        Console.WriteLine($"|{"",2}{"Id",-4}|{"",2}{"Nombre",-25}|{"",2}{"Ciudad",-20}|{"",2}{"Entrenador",-20}|{"",2}{"Activo",-20}|");
        Console.WriteLine($"=========================================================================================================");
        foreach (Equipo e in equipos)
        {
            string activo = e.Activo ? "Si" : "No";
            
            
            Console.WriteLine($"|{"",2}{e.EquipoID,-4}|{"",2}{e.Nombre,-25}|{"",2}{e.Ciudad,-20}|{"",2}{e.Entrenador,-20}|{"",2}{activo,-20}|");
        }
        Console.WriteLine($"=========================================================================================================");
        Console.ReadKey();
        Salir("Volviendo a menu Equipo");
    }

    private static void ListarJugadoresEquipo(GestorDbContext gdc)
    {
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.SetCursorPosition(0,1);
        Console.Write("Escribe id del Equipo: ");
        string idTexto = CampoEscrituraObligatoria(2, 23, 1);
        if (idTexto == "*")
        {
            Salir("Volviendo a menu Equipo");
            return;
        }
        int idEquipo = int.Parse(idTexto);
        if (!gdc.ExisteEquipo(idEquipo))
        {
            Console.SetCursorPosition(0,2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No existe equipo con ese id");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.Clear();
        Equipo e = gdc.ListaJugadoresEquipo(idEquipo);
        if (e.ListaJugador.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("No hay jugadores en el equipo");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.WriteLine($"================================================================");
        Console.WriteLine($"|{"",24}{e.Nombre.ToUpper(),-38}|");
        Console.WriteLine($"================================================================");
        Console.WriteLine($"|{"",1}{$"Id equipo: {e.EquipoID}",-61}|");
        Console.WriteLine($"|{"",1}{$"Ciudad: {e.Ciudad}",-61}|");
        Console.WriteLine($"|{"",1}{$"Entrenador: {e.Entrenador}",-61}|");
        Console.WriteLine($"================================================================");
        Console.WriteLine($"|{"",2}{"Id",-6}|{"",2}{"Nombre",-15}|{"",2}{"Posicion",-15}|{"",2}{"Dorsal",-15}|");
        Console.WriteLine($"================================================================");
        foreach (var j in e.ListaJugador)
        {
            Console.WriteLine($"|{"",2}{j.JugadorId,-6}|{"",2}{j.Nombre,-15}|{"",2}{j.Posicion,-15}|{"",2}{j.Dorsal,-15}|");
        }
        Console.WriteLine($"================================================================");
        Console.ReadKey();
        Salir("Volviendo a menu Equipo");
        
    }

    private static void BuscarJugador(GestorDbContext gdc)
    {
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.SetCursorPosition(0,1);
        Console.WriteLine("Escribir nombre de jugador:");
        string nombre = CampoEscrituraObligatoria(1, 28, 1);
        if (nombre == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        if (gdc.BuscarJugador(nombre, out List<Jugador> listaJugadores))
        {
            Console.Clear();
            if (listaJugadores.Count > 1)
            {
                Console.WriteLine($"Se encontraron {listaJugadores.Count} jugadores.");
                for (int i = 0; i < listaJugadores.Count; i++)
                {
                    Console.WriteLine($"{i+1}) Jugador:");
                    Console.WriteLine("================================");
                    Console.WriteLine($"|{"",9}{listaJugadores[i].Nombre.ToUpper(),-21}|");
                    Console.WriteLine("================================");
                
                    Console.WriteLine($"|{"",1}{$"Id: {listaJugadores[i].JugadorId}",-29}|");
                    Console.WriteLine($"|{"",1}{$"Nombre: {listaJugadores[i].Nombre}",-29}|");
                    Console.WriteLine($"|{"",1}{$"Dorsal: {listaJugadores[i].Dorsal}",-29}|");
                    Console.WriteLine($"|{"",1}{$"Posicion: {listaJugadores[i].Posicion}",-29}|");
                    if (listaJugadores[0].Equipo != null)
                    {
                        Console.WriteLine("|------------------------------|");
                        Console.WriteLine($"|{"",1}{$"Equipo: {listaJugadores[i].Equipo.Nombre}",-29}|");
                        Console.WriteLine($"|{"",1}{$"Ciudad: {listaJugadores[i].Equipo.Ciudad}",-29}|");
                        Console.WriteLine($"|{"",1}{$"Entrenador: {listaJugadores[i].Equipo.Entrenador}",-29}|");
                    }
                    Console.WriteLine("================================");
                    Console.WriteLine($"Quieres salir?(S/N)");
                    ConsoleKeyInfo k = Console.ReadKey(true);
                    if (k.Key == ConsoleKey.S)
                    {
                        Console.Clear();
                        Salir("Volviendo a menu Jugador");
                        Console.Clear();
                        return;
                    }
                    Console.Clear();
                }
                
            }
            else
            {
                Console.WriteLine("================================");
                Console.WriteLine($"|{"",9}{listaJugadores[0].Nombre.ToUpper(),-21}|");
                Console.WriteLine("================================");
                
                Console.WriteLine($"|{"",1}{$"Id: {listaJugadores[0].JugadorId}",-29}|");
                Console.WriteLine($"|{"",1}{$"Nombre: {listaJugadores[0].Nombre}",-29}|");
                Console.WriteLine($"|{"",1}{$"Dorsal: {listaJugadores[0].Dorsal}",-29}|");
                Console.WriteLine($"|{"",1}{$"Posicion: {listaJugadores[0].Posicion}",-29}|");
                if (listaJugadores[0].Equipo != null)
                {
                    Console.WriteLine("|------------------------------|");
                    Console.WriteLine($"|{"",1}{$"Equipo: {listaJugadores[0].Equipo.Nombre}",-29}|");
                    Console.WriteLine($"|{"",1}{$"Ciudad: {listaJugadores[0].Equipo.Ciudad}",-29}|");
                    Console.WriteLine($"|{"",1}{$"Entrenador: {listaJugadores[0].Equipo.Entrenador}",-29}|");
                }
                Console.WriteLine("================================");
                Console.ReadKey(true);
                
            }
            Salir("Volviendo a menu Jugador");
            
        }
        else
        {
            Console.SetCursorPosition(0,2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No existe el jugador");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Jugador");
        }
    }

    private static void ModificarJugador(GestorDbContext gdc)
    {
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.SetCursorPosition(0,1);
        Console.WriteLine("Escribe id del equipo:");
        string idEquipoTexto = CampoEscrituraObligatoria(2, 23, 1);
        if (idEquipoTexto == "*")
        {
            return;
        }
        int idEquipo = int.Parse(idEquipoTexto);
        if (!gdc.ExisteEquipo(idEquipo))
        {
            EspacioBlancos(23,1);
            Console.SetCursorPosition(23,1);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No existe el equipo");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.SetCursorPosition(0,2);
        Console.WriteLine($"Escribe el id del jugador:");
        string idJugadorTexto = CampoEscrituraObligatoria(2, 27, 2);
        if (idJugadorTexto == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        int idJugador = int.Parse(idJugadorTexto);
        if (!gdc.ExisteJugarEquipo(idEquipo, idJugador))
        {
            EspacioBlancos(27,2);
            Console.SetCursorPosition(27,2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No existe el jugador en el equipo");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.Clear();
        Console.WriteLine($"Menu modificacion de jugador");
        int dorsalVistaPrevia = gdc.DorsalJugador(idJugador);
        Console.WriteLine($"Dorsal previo: {dorsalVistaPrevia}");
        Console.WriteLine($"Dorsal nuevo:");
        if(CampoEscrituraOpcional(2, 14, 2, out string valor))
        {
            int dorsalNuevo = int.Parse(valor);
            Console.SetCursorPosition(0,3);
            if (gdc.CambiarDorsal(idJugador, idEquipo, dorsalNuevo, out string mensaje))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{mensaje}");
                Console.ResetColor();
                Console.ReadKey(true);
                
            }
            else
            {
                if (dorsalVistaPrevia == dorsalNuevo)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"Introduciste el mismo dorsal");
                    Console.ResetColor();
                    Console.ReadKey(true);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"{mensaje}");
                    Console.ResetColor();
                    Console.ReadKey(true);
                }
                
            }
        }
        Console.Clear();
        Console.WriteLine($"Menu modificacion de jugador");
        string posicionVistaPrevia = gdc.PosicionJugador(idJugador);
        Console.WriteLine($"Posicion: {posicionVistaPrevia}");
        Console.WriteLine($"Posicion nueva:");
        if (CampoEscrituraOpcional(3, 16, 2, out string valor1))
        {
            string posicionNueva = valor1;
            Console.SetCursorPosition(0,3);
            if (posicionNueva == posicionVistaPrevia)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"Introduciste la misma posicio");
                Console.ResetColor();
                Console.ReadKey(true);
                Salir("Volviendo a menu Jugador");
                return;
            }
            if (gdc.CambiarPosicion(idJugador, idEquipo, posicionNueva, out string mensaje))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{mensaje}");
                Console.ResetColor();
                Console.ReadKey(true);
                
            }
            else
            {
                
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"{mensaje}");
                Console.ResetColor();
                Console.ReadKey(true);
            }
           
        }
        Salir("Volviendo a menu Jugador");
        
    }

    private static void ModificarEquipo(GestorDbContext gdc)
    {
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.SetCursorPosition(0,1);
        Console.WriteLine("Escribe id del equipo: ");
        string idEquipoTexto = CampoEscrituraObligatoria(2, 23, 1);
        if (idEquipoTexto == "*")
        {
            Salir("Volviendo a menu Equipo");
            return;
        }
        int idEquipo =  int.Parse(idEquipoTexto);
        if (!gdc.ExisteEquipo(idEquipo))
        {
            EspacioBlancos(23,1);
            Console.SetCursorPosition(23,1);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No existe el equipo");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Equipo");
            return;
        }
        Console.Clear();
        Console.WriteLine($"Modificar equipo:");
        string ciudadPrevia = gdc.ObtenerCiudad(idEquipo);
        Console.WriteLine($"Ciudad: {ciudadPrevia}");
        Console.WriteLine($"Ciudad nueva:");
        if (CampoEscrituraOpcional(1, 14, 2, out string valor1))
        {
            string ciudadEscrita =  valor1;
            Console.SetCursorPosition(0,3);
            if (gdc.CambiarCiudad(idEquipo, ciudadEscrita, out string mensaje))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{mensaje}");
                Console.ResetColor();
                Console.ReadKey(true);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"{mensaje}");
                Console.ResetColor();
                Console.ReadKey(true);
            }
        }
        Salir("Volviendo a menu Equipo");
    }

    private static void EliminarJugador(GestorDbContext gdc)
    {
        Console.WriteLine("En todos los campos si desea cancelar operacion escriba '*'");
        Console.WriteLine("Escribe id del jugador: ");
        string idJugadorTexto = CampoEscrituraObligatoria(2, 24, 1);
        if (idJugadorTexto == "*")
        {
            Salir("Volviendo a menu Jugador");
            return;
        }
        int idJugador = int.Parse(idJugadorTexto);
        if (!gdc.ExisteJugador(idJugador))
        {
            Console.SetCursorPosition(0,2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No existe el jugador");
            Console.ResetColor();
            Console.ReadKey(true);
            Salir("Volviendo a menu Jugador");
            return;
        }
        Console.SetCursorPosition(0,2);
        if (gdc.EliminarJugador(idJugador, out string mensaje))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{mensaje}");
            Console.ResetColor();
            Console.ReadKey(true);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{mensaje}");
            Console.ResetColor();
            Console.ReadKey(true);
        }
        Salir("Volviendo a menu Jugador");
        
    }

    public static void Plantillas(GestorDbContext gdc)
    {
        List<Equipo> listaEquipos = gdc.ListarEquipos();
        List<Equipo>listaEquiposConJugadores = listaEquipos.Where(e=>e.ListaJugador.Count>0).ToList();
        if (listaEquiposConJugadores.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("No hay equipos");
            Console.ResetColor();
            Console.ReadKey(true);
            return;
        }

        int numEquipo = 1;
        foreach (var e in listaEquiposConJugadores)
        {
            Console.WriteLine($"Equipo {numEquipo++} de {listaEquiposConJugadores.Count}");
            Console.WriteLine($"================================================================");
            Console.WriteLine($"|{"",24}{e.Nombre.ToUpper(),-38}|");
            Console.WriteLine($"================================================================");
            Console.WriteLine($"|{"",1}{$"Id equipo: {e.EquipoID}",-61}|");
            Console.WriteLine($"|{"",1}{$"Ciudad: {e.Ciudad}",-61}|");
            Console.WriteLine($"|{"",1}{$"Entrenador: {e.Entrenador}",-61}|");
            Console.WriteLine($"================================================================");
            Console.WriteLine($"|{"",2}{"Id",-6}|{"",2}{"Nombre",-15}|{"",2}{"Posicion",-15}|{"",2}{"Dorsal",-15}|");
            Console.WriteLine($"================================================================");
            foreach (var j in e.ListaJugador)
            {
                Console.WriteLine($"|{"",2}{j.JugadorId,-6}|{"",2}{j.Nombre,-15}|{"",2}{j.Posicion,-15}|{"",2}{j.Dorsal,-15}|");
            }
            Console.WriteLine($"================================================================");
            Console.WriteLine($"Quieres salir?(S/N)");
            ConsoleKeyInfo k = Console.ReadKey(true);
            if (k.Key == ConsoleKey.S)
            {
                Console.Clear();
                Salir("Volviendo al menu principal");
                return;
            }
            Console.Clear();
        }
        Console.Clear();
        Salir("Volviendo al menu principal");
    }

    public static void Salir(string mensaje)
    {
        Console.Clear();
        Console.CursorVisible = false;
        Console.ForegroundColor = ConsoleColor.Yellow;
        for (int i = 0; i < 21; i++)
        {
            string puntos = new string('.', i % 4);

            Console.Clear();
            Console.WriteLine($"{mensaje}{puntos}");
            
            Thread.Sleep(150);
        }
        Console.ResetColor();
        Console.Clear();
        Console.CursorVisible = true;
    }
    
    public static void MostrarIntroColorida()
    {
        Console.CursorVisible = false;

        
        ConsoleColor[] colores = {
            ConsoleColor.Red,
            ConsoleColor.DarkYellow,
            ConsoleColor.Yellow,
            ConsoleColor.Green,
            ConsoleColor.Cyan,
            ConsoleColor.Blue,
            ConsoleColor.Magenta
        };
        
        for (int i = 0; i < 21; i++)
        {
           
            Console.ForegroundColor = colores[i % colores.Length];
            string puntos = new string('.', i % 4);

            Console.Clear();
            
            Console.WriteLine("\n\n");
            Console.WriteLine("      =========================================");
            Console.WriteLine("        SISTEMA DE PERSISTENCIA Y ORM - UT10   ");
            Console.WriteLine("             CAMPEONATO DE FÚTBOL C#           ");
            Console.WriteLine("        Created by Public static class Alvaro");
            Console.WriteLine("      =========================================");
            
            Console.WriteLine($"\n            Cargando base de datos{puntos}");
            
            Thread.Sleep(150);
        }

        
        Console.ResetColor();
        Console.Clear();
        Console.CursorVisible = true;
    }
}
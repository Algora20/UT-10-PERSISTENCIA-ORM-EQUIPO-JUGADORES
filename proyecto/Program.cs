using proyecto.modelo;

namespace proyecto;

class Program
{
    static void Main(string[] args)
    {
        CampeonatoContext db = new CampeonatoContext();
        GestorDbContext gdc = new GestorDbContext(db);
        db.Database.EnsureCreated();
        bool salir = false;
        Menus.MostrarIntroColorida();
        do
        {
            
            Console.WriteLine();
            Console.Clear();
            Menus.MenuPrincipal();
            ConsoleKeyInfo k =  Console.ReadKey(true);
            if (!int.TryParse(k.KeyChar.ToString(), out int opcion))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Valor no valida");
                Console.ResetColor();
                Console.ReadKey(true);
                continue;
            }
            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    Menus.MenuEquipo(gdc);
                    Console.Clear();
                    break;
                case 2:
                    Console.Clear();
                    Menus.MenuJugador(gdc);
                    Console.Clear();
                    break;
                case 3:
                    Console.Clear();
                    Menus.Plantillas(gdc);
                    Console.Clear();
                    break;
                case 0:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Menus.Salir("Saliendo del programa");
                    salir = true;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opcion no valida");
                    Console.ResetColor();
                    Console.ReadKey(true);
                    break;
            }
        } while (!salir);

    }
}
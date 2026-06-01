using Microsoft.EntityFrameworkCore;

namespace proyecto.modelo;

public class GestorDbContext
{
    private CampeonatoContext db;

    public GestorDbContext(CampeonatoContext dbContext)
    {
        db = dbContext;
    }
    
    public bool ExisteEquipo(int idEquipo)
    {
        return db.Equipos.Any(e=> e.EquipoID==idEquipo);
    }

    public bool ExisteJugador(int idJugador)
    {
        return db.Jugadores.Any(j => j.JugadorId==idJugador);
    }

    public bool ExisteJugarEquipo(int idEquipo, int idJugador)
    {
        return db.Jugadores.Any(j=>j.JugadorId==idJugador && j.EquipoId==idEquipo);
    }
    
    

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
    
    public bool CrearEquipo(Equipo e)
    {
        db.Equipos.Add(e);
        db.SaveChanges();
        return true;
    }

    public List<Jugador> ListaJugadores()
    {
        return db.Jugadores.OrderBy(j => j.JugadorId).ToList();
    }
    
    public List<Equipo> ListarEquipos()
    {
        List<Equipo> listaEquipos = db.Equipos.Include(e => e.ListaJugador.OrderBy(j=>j.JugadorId)).OrderBy(e => e.EquipoID).ToList();
        return listaEquipos;
    }
    
    
    
    public Equipo ListaJugadoresEquipo(int idEquipo)
    {
        Equipo? e = db.Equipos.Include(e => e.ListaJugador.OrderBy(j=>j.JugadorId)).FirstOrDefault(e => e.EquipoID == idEquipo);
        
        return e;
    }
    
    public List<Jugador> JugadorEquipo()
    {
        return db.Jugadores.Include(j=>j.Equipo).OrderBy(j2=>j2.JugadorId).ToList();
    }
    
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
    
    
    public Equipo ObtenerEquipo(int idEquipo)
    {
        Equipo? equipo = db.Equipos.FirstOrDefault(e =>e.EquipoID == idEquipo);
        return equipo;
    }
    
    public string ObtenerCiudad(int idEquipo)
    {
        Equipo? e = db.Equipos.FirstOrDefault(e=>e.EquipoID == idEquipo);
        return e.Ciudad;
    }

    public int DorsalJugador(int idJugador)
    {
        return db.Jugadores.Where(j=>j.JugadorId==idJugador).Select(j=>j.Dorsal).FirstOrDefault();
    }

    public string PosicionJugador(int idJugador)
    {
        Jugador? j = db.Jugadores.FirstOrDefault(j=>j.JugadorId==idJugador);
        return j.Posicion;
    }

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

    

    private List<int> ListarDorsalesEquipo(int idEquipo)
    {
        List<int>dorsales= db.Jugadores.Where(j=>j.EquipoId==idEquipo).Select(j=>j.Dorsal).ToList();
        return dorsales;
    }

    public bool DorsalLibreEquipo(int dorsal, int idEquipo)
    {
        List<int> dorsales = ListarDorsalesEquipo(idEquipo);
        bool libre = !dorsales.Contains(dorsal);
        return libre;
    }
    
    
}
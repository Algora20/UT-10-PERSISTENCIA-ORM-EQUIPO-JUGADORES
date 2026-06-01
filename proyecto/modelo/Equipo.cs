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
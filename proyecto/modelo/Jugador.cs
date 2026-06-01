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
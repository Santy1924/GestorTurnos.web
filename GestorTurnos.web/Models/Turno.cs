namespace GestorTurnos.web.Data.Entities;

public class Turno
{
    public int Id { get; set; }
    
    public int Numero { get; set; }

    public DateTime FechaHoraSolicitud { get; set; } = DateTime.Now;

    public bool Atendido { get; set; } = false;

    public int? AfiliadoId { get; set; }
    public Afiliado? Afiliado { get; set; }

    public int? CajaId { get; set; }
    public Caja? Caja { get; set; }
}
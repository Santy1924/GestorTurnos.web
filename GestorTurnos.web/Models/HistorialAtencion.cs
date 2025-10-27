namespace GestorTurnos.web.Data.Entities;

public class HistorialAtencion
{
    public int Id { get; set; }
    public int TurnoId { get; set; }
    public Turno Turno { get; set; }
    public DateTime FechaHoraAtencion { get; set; }
    public string Observaciones { get; set; }
}
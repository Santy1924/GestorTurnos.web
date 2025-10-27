namespace GestorTurnos.web.Data.Entities;

public class Afiliado : Persona
{
    public DateTime FechaAfiliacion { get; set; } = DateTime.Now;

    public string CodigoQr { get; set; }
    
    public bool Activo { get; set; } = true;
}

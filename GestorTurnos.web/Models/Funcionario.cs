namespace GestorTurnos.web.Data.Entities;

public class Funcionario : Persona
{
    public string Usuario { get; set; }
    public string ClaveHash { get; set; }

    public int? CajaId { get; set; }
    public Caja? CajaAsignada { get; set; }
}
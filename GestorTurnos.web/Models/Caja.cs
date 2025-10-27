namespace GestorTurnos.web.Data.Entities;

public class Caja
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public bool Abierta { get; set; }
    public int? FuncionarioId { get; set; }
    public Funcionario? FuncionarioAsignado { get; set; }
}
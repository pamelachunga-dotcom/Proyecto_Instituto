namespace Proyecto_Instituto.Models.Entities;

public class MedioPago
{
    public int IdMedioPago { get; set; }
    public string Nombre { get; set; } = "";

    public List<PagoMatricula> PagosMatriculas { get; set; } = new();
}
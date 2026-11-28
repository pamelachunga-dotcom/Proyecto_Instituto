namespace Proyecto_Instituto.Models.Entities;

public class Modalidad
{
    public int IdModalidad { get; set; }
    public string Nombre { get; set; } = "";

    public List<Matricula> Matriculas { get; set; } = new();
}
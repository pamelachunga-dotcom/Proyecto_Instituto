namespace Proyecto_Instituto.Models.Entities;

public class Ciclo
{
    public int IdCiclo { get; set; }
    public int NumeroCiclo { get; set; }
    public int DuracionMeses { get; set; }

    public List<MallaCurricular> MallasCurriculares { get; set; } = new();
}
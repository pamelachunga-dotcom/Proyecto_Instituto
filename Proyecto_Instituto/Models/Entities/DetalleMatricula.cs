namespace Proyecto_Instituto.Models.Entities;

public class DetalleMatricula
{
    public int IdDetalleMatricula { get; set; }
    public int IdMatricula { get; set; }
    public int IdCurso { get; set; }
    public decimal PrecioAplicado { get; set; }

    public Matricula Matricula { get; set; } = null!;
    public Curso Curso { get; set; } = null!;
}
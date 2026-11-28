namespace Proyecto_Instituto.Models.Entities;

public class Curso
{
    public int IdCurso { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public decimal PrecioBase { get; set; }

    public List<DetalleMalla> DetallesMallas { get; set; } = new();
    public List<DetalleMatricula> DetallesMatriculas { get; set; } = new();
}
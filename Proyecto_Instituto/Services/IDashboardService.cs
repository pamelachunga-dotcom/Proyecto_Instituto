using Proyecto_Instituto.DTOs;

namespace Proyecto_Instituto.Services;

public interface IDashboardService
{
    Task<DashboardDto> ObtenerDashboardAsync(int limiteActividad = 10);
}

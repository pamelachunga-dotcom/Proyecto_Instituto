using Microsoft.AspNetCore.Mvc;
using Proyecto_Instituto.DTOs;
using Proyecto_Instituto.Services;

namespace Proyecto_Instituto.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard([FromQuery] int limiteActividad = 10)
    {
        if (limiteActividad <= 0)
            limiteActividad = 10;

        if (limiteActividad > 50)
            limiteActividad = 50;

        var data = await dashboardService.ObtenerDashboardAsync(limiteActividad);
        return Ok(data);
    }
}
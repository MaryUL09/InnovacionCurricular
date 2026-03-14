using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    
    [ApiController]
[Route("api/[controller]")]
public class AreaConocimientoController : ControllerBase
{
    private static List<AreaConocimientoDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(AreaConocimientoDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }
}
}
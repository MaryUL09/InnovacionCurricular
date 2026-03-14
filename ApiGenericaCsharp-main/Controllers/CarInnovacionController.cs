using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    
    [ApiController]
[Route("api/[controller]")]
public class CarInnovacionController : ControllerBase
{
    private static List<CarInnovacionDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(CarInnovacionDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }
}
}
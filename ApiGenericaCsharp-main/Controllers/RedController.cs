using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    
    [ApiController]
[Route("api/[controller]")]
public class RedController : ControllerBase
{
    private static List<RedDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(RedDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }
}
}
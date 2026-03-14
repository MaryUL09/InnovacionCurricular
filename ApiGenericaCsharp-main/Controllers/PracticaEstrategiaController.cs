using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class PracticaEstrategiaController : ControllerBase
{
    private static List<PracticaEstrategiaDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(PracticaEstrategiaDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }
}
}
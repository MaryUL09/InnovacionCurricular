using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    
    [ApiController]
[Route("api/[controller]")]
public class TerminoClaveController : ControllerBase
{
    private static List<TerminoClaveDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(TerminoClaveDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }

    [HttpDelete("{termino}")]
    public IActionResult Delete(string termino)
    {
        var item = lista.FirstOrDefault(x => x.Termino == termino);
        if (item == null) return NotFound();

        lista.Remove(item);
        return Ok();
    }
}
}
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class AreaAplicacionController : ControllerBase
{
    private static List<AreaAplicacionDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(AreaAplicacionDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = lista.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();

        lista.Remove(item);
        return Ok();
    }
}
}
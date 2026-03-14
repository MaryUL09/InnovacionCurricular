using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class LineaInvestigacionController : ControllerBase
{
    private static List<LineaInvestigacionDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(LineaInvestigacionDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }

    [HttpPut("{nombre}")]
    public IActionResult Put(string nombre, LineaInvestigacionDTO dto)
    {
        var item = lista.FirstOrDefault(x => x.Nombre == nombre);
        if (item == null) return NotFound();

        item.Nombre = dto.Nombre;
        item.Descripcion = dto.Descripcion;
        return Ok(item);
    }

    [HttpDelete("{nombre}")]
    public IActionResult Delete(string nombre)
    {
        var item = lista.FirstOrDefault(x => x.Nombre == nombre);
        if (item == null) return NotFound();

        lista.Remove(item);
        return Ok();
    }
}
}
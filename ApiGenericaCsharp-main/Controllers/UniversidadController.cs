using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    

[ApiController]
[Route("api/[controller]")]
public class UniversidadController : ControllerBase
{
    private static List<UniversidadDTO> lista = new List<UniversidadDTO>();

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(lista);
    }

    [HttpPost]
    public IActionResult Post(UniversidadDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }

    [HttpPut("{nombre}")]
    public IActionResult Put(string nombre, UniversidadDTO dto)
    {
        var item = lista.FirstOrDefault(x => x.Nombre == nombre);
        if (item == null) return NotFound();

        item.Nombre = dto.Nombre;
        item.Tipo = dto.Tipo;
        item.Ciudad = dto.Ciudad;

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
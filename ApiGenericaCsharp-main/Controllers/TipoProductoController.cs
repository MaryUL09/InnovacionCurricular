using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    
    [ApiController]
[Route("api/[controller]")]
public class TipoProductoController : ControllerBase
{
    private static List<TipoProductoDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(TipoProductoDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, TipoProductoDTO dto)
    {
        var item = lista.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();

        item.Categoria = dto.Categoria;
        item.Clase = dto.Clase;
        item.Nombre = dto.Nombre;
        item.Tipologia = dto.Tipologia;

        return Ok(item);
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
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using ApiGenericaCsharp;
namespace ApiGenericaCsharp.Controllers
{
    [ApiController]
[Route("api/[controller]")]
public class AliadoController : ControllerBase
{
    private static List<AliadoDTO> lista = new();

    [HttpGet]
    public IActionResult Get() => Ok(lista);

    [HttpPost]
    public IActionResult Post(AliadoDTO dto)
    {
        lista.Add(dto);
        return Ok(dto);
    }

    [HttpPut("{nit}")]
    public IActionResult Put(long nit, AliadoDTO dto)
    {
        var item = lista.FirstOrDefault(x => x.Nit == nit);
        if (item == null) return NotFound();

        item.RazonSocial = dto.RazonSocial;
        item.NombreContacto = dto.NombreContacto;
        item.Correo = dto.Correo;
        item.Telefono = dto.Telefono;
        item.Ciudad = dto.Ciudad;

        return Ok(item);
    }

    [HttpDelete("{nit}")]
    public IActionResult Delete(long nit)
    {
        var item = lista.FirstOrDefault(x => x.Nit == nit);
        if (item == null) return NotFound();

        lista.Remove(item);
        return Ok();
    }
}

}
using Brand.Application.Services;
using Brand.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Brand.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MarcasAutosController(
    IMarcaAutoService service,
    ILogger<MarcasAutosController> logger
) : ControllerBase
{
    [SwaggerOperation(
        Summary = "Get All Car Brands",
        Description = "Devuelve todas las marcas de autos registradas."
    )]
    [ProducesResponseType(typeof(IEnumerable<MarcaAutoDto>), StatusCodes.Status200OK)]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MarcaAutoDto>>> Get(CancellationToken ct)
    {
        logger.LogInformation("API: solicitando marcas...");
        var items = await service.GetAllAsync(ct);

        var data = items
            .OrderBy(x => x.Nombre)
            .Select(x => new MarcaAutoDto(x.Id, x.Nombre))
            .ToList();

        return Ok(data);
    }

    [SwaggerOperation(
        Summary = "Create Car Brand",
        Description = "Crea una nueva marca de autos si no existe."
    )]
    [ProducesResponseType(typeof(MarcaAutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost]
    public async Task<ActionResult<MarcaAutoDto>> Create([FromBody] string nombre, CancellationToken ct)
    {
        try
        {
            var created = await service.CreateAsync(nombre, ct);
            var dto = new MarcaAutoDto(created.Id, created.Nombre);
            return CreatedAtAction(nameof(Get), null, dto);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Error de validación al crear marca");
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Conflicto al crear marca");
            return Conflict(new { error = ex.Message });
        }
    }
}

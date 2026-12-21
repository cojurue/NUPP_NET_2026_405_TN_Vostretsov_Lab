using Microsoft.AspNetCore.Mvc;
using VetClinic.Common.Services;
using VetClinic.Infrastructure.Models;
using VetClinic.REST.Models;

namespace VetClinic.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeterinariansController : ControllerBase
{
    private readonly ICrudServiceAsync<VeterinarianModel> _vetService;

    public VeterinariansController(ICrudServiceAsync<VeterinarianModel> vetService)
    {
        _vetService = vetService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VeterinarianResponseModel>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<VeterinarianModel> items = page.HasValue && amount.HasValue
            ? await _vetService.ReadAllAsync(page.Value, amount.Value)
            : await _vetService.ReadAllAsync();

        var result = items.Select(MapToResponse).ToList();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VeterinarianResponseModel>> GetById(Guid id)
    {
        try
        {
            var vet = await _vetService.ReadAsync(id);
            return Ok(MapToResponse(vet));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<ActionResult<VeterinarianResponseModel>> Create([FromBody] CreateVeterinarianModel model)
    {
        var entity = new VeterinarianModel
        {
            FullName = model.FullName,
            Specialization = model.Specialization,
            YearsOfExperience = model.YearsOfExperience
        };

        await _vetService.CreateAsync(entity);
        var response = MapToResponse(entity);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VeterinarianResponseModel>> Update(Guid id, [FromBody] UpdateVeterinarianModel model)
    {
        VeterinarianModel entity;
        try
        {
            entity = await _vetService.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        entity.FullName = model.FullName;
        entity.Specialization = model.Specialization;
        entity.YearsOfExperience = model.YearsOfExperience;

        await _vetService.UpdateAsync(entity);
        return Ok(MapToResponse(entity));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        VeterinarianModel entity;
        try
        {
            entity = await _vetService.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        await _vetService.RemoveAsync(entity);
        return NoContent();
    }

    private static VeterinarianResponseModel MapToResponse(VeterinarianModel vet) => new()
    {
        Id = vet.ExternalId,
        FullName = vet.FullName,
        Specialization = vet.Specialization,
        YearsOfExperience = vet.YearsOfExperience
    };
}

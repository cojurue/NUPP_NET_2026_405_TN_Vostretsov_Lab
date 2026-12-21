using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Common.Services;
using VetClinic.Infrastructure.Models;
using VetClinic.REST.Models;

namespace VetClinic.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DogsController : ControllerBase
{
    private readonly ICrudServiceAsync<DogModel> _dogService;

    public DogsController(ICrudServiceAsync<DogModel> dogService)
    {
        _dogService = dogService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DogResponseModel>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<DogModel> items = page.HasValue && amount.HasValue
            ? await _dogService.ReadAllAsync(page.Value, amount.Value)
            : await _dogService.ReadAllAsync();

        return Ok(items.Select(MapToResponse).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DogResponseModel>> GetById(Guid id)
    {
        try
        {
            var dog = await _dogService.ReadAsync(id);
            return Ok(MapToResponse(dog));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Veterinarian,Client")]
    public async Task<ActionResult<DogResponseModel>> Create([FromBody] CreateDogModel model)
    {
        var entity = new DogModel
        {
            Name = model.Name,
            Age = model.Age,
            WeightKg = model.WeightKg,
            Breed = model.Breed,
            IsVaccinated = model.IsVaccinated,
            TrainingLevel = model.TrainingLevel
        };

        await _dogService.CreateAsync(entity);
        var response = MapToResponse(entity);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Veterinarian")]
    public async Task<ActionResult<DogResponseModel>> Update(Guid id, [FromBody] UpdateDogModel model)
    {
        DogModel entity;
        try
        {
            entity = await _dogService.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        entity.Name = model.Name;
        entity.Age = model.Age;
        entity.WeightKg = model.WeightKg;
        entity.Breed = model.Breed;
        entity.IsVaccinated = model.IsVaccinated;
        entity.TrainingLevel = model.TrainingLevel;

        await _dogService.UpdateAsync(entity);
        return Ok(MapToResponse(entity));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        DogModel entity;
        try
        {
            entity = await _dogService.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        await _dogService.RemoveAsync(entity);
        return NoContent();
    }

    private static DogResponseModel MapToResponse(DogModel dog) => new()
    {
        Id = dog.ExternalId,
        Name = dog.Name,
        Age = dog.Age,
        WeightKg = dog.WeightKg,
        Breed = dog.Breed,
        IsVaccinated = dog.IsVaccinated,
        TrainingLevel = dog.TrainingLevel
    };
}

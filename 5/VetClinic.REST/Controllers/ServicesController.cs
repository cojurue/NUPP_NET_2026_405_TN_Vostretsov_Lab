using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Common.Services;
using VetClinic.Infrastructure.Models;
using VetClinic.REST.Models;

namespace VetClinic.REST.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ICrudServiceAsync<ServiceModel> _clinicService;

    public ServicesController(ICrudServiceAsync<ServiceModel> clinicService)
    {
        _clinicService = clinicService;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceResponseModel>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        IEnumerable<ServiceModel> items = page.HasValue && amount.HasValue
            ? await _clinicService.ReadAllAsync(page.Value, amount.Value)
            : await _clinicService.ReadAllAsync();

        return Ok(items.Select(MapToResponse).ToList());
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceResponseModel>> GetById(Guid id)
    {
        try
        {
            var service = await _clinicService.ReadAsync(id);
            return Ok(MapToResponse(service));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ServiceResponseModel>> Create([FromBody] CreateServiceModel model)
    {
        var entity = new ServiceModel
        {
            Title = model.Title,
            BasePrice = model.BasePrice
        };

        await _clinicService.CreateAsync(entity);
        var response = MapToResponse(entity);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        ServiceModel entity;
        try
        {
            entity = await _clinicService.ReadAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        await _clinicService.RemoveAsync(entity);
        return NoContent();
    }

    private static ServiceResponseModel MapToResponse(ServiceModel service) => new()
    {
        Id = service.ExternalId,
        Title = service.Title,
        BasePrice = service.BasePrice
    };
}

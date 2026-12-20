using MediatR;
using Microsoft.AspNetCore.Mvc;
using ModularMonolith.Modules.Catalog.Contracts;
using ModularMonolith.Modules.Catalog.Features.Categories.Commands;
using ModularMonolith.Modules.Catalog.Features.Categories.Queries;

namespace ModularMonolith.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll()
    {
        var categories = await _mediator.Send(new GetAllCategoriesQuery());
        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryRequest request)
    {
        var command = new CreateCategoryCommand(request.Name, request.Description);
        var category = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAll), new { id = category.Id }, category);
    }
}

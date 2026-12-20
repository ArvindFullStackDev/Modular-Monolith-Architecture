using MediatR;
using ModularMonolith.Modules.Catalog.Contracts;

namespace ModularMonolith.Modules.Catalog.Features.Categories.Queries;

public record GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;

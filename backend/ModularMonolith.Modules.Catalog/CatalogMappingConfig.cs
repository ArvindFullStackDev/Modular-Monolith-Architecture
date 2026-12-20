using Mapster;
using ModularMonolith.Modules.Catalog.Contracts;
using ModularMonolith.Modules.Catalog.Entities;

namespace ModularMonolith.Modules.Catalog;

public static class CatalogMappingConfig
{
    public static void Configure()
    {
        TypeAdapterConfig<Product, ProductDto>.NewConfig()
            .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : null);

        TypeAdapterConfig<Category, CategoryDto>.NewConfig();
    }
}

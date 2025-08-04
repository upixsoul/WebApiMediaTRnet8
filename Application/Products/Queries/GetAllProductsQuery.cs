using MediatR;
using Microsoft.EntityFrameworkCore;
using WebApiMediaTRnet8.Infrastructure.Data;

namespace WebApiMediaTRnet8.Application.Products.Queries
{
    // Application/Products/Queries/GetAllProductsQuery.cs
    public record GetAllProductsQuery : IRequest<List<ProductDto>>;

    public class GetAllProductsHandler(AppDbContext context) : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
    {
        public async Task<List<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await context.Products.ToListAsync(cancellationToken);
            return products
                .Select(p => new ProductDto(p.Id, p.Name, p.Price))
                .ToList();
        }
    }

}

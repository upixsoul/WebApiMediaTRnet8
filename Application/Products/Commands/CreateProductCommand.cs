using MediatR;
using WebApiMediaTRnet8.Domain.Entities;
using WebApiMediaTRnet8.Infrastructure.Data;

namespace WebApiMediaTRnet8.Application.Products.Commands
{
    // Application/Products/Commands/CreateProductCommand.cs
    public record CreateProductCommand(CreateProductDto ProductDto) : IRequest<ProductDto>;

    public class CreateProductHandler(AppDbContext context) : IRequestHandler<CreateProductCommand, ProductDto>
    {
        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var entity = new Product
            {
                Name = request.ProductDto.Name,
                Price = request.ProductDto.Price
            };

            context.Products.Add(entity);
            await context.SaveChangesAsync(cancellationToken);

            return new ProductDto(entity.Id, entity.Name, entity.Price);
        }
    }

}

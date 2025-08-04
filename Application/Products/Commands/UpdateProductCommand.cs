using MediatR;
using WebApiMediaTRnet8.Infrastructure.Data;

namespace WebApiMediaTRnet8.Application.Products.Commands
{
    // Application/Products/Commands/UpdateProductCommand.cs
    public record UpdateProductCommand(int Id, CreateProductDto ProductDto) : IRequest<ProductDto>;

    public class UpdateProductHandler(AppDbContext context) : IRequestHandler<UpdateProductCommand, ProductDto>
    {
        public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await context.Products.FindAsync(new object[] { request.Id }, cancellationToken);

            if (product is null)
                throw new KeyNotFoundException("Product not found");

            product.Name = request.ProductDto.Name;
            product.Price = request.ProductDto.Price;

            await context.SaveChangesAsync(cancellationToken);

            return new ProductDto(product.Id, product.Name, product.Price);
        }
    }

}

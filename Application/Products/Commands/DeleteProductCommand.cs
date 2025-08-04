using MediatR;
using WebApiMediaTRnet8.Infrastructure.Data;

namespace WebApiMediaTRnet8.Application.Products.Commands
{
    // Application/Products/Commands/DeleteProductCommand.cs
    public record DeleteProductCommand(int Id) : IRequest, IRequest<Unit>;

    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Unit>
    {
        private readonly AppDbContext _context;

        public DeleteProductHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);

            if (product is null)
                throw new KeyNotFoundException("Product not found");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }


}

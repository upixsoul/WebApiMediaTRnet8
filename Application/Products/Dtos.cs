namespace WebApiMediaTRnet8.Application.Products
{
    // Application/Products/Dtos.cs
    public record ProductDto(int Id, string Name, decimal Price);
    public record CreateProductDto(string Name, decimal Price);

}

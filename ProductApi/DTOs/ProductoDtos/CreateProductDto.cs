namespace ProductApi.DTOs.ProductoDtos
{
  public class CreateProductDto
  {
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public string Categoria { get; set; }
  }
}

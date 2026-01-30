using AutoMapper;
using ProductApi.DTOs.ProductoDtos;
using ProductApi.Models;

namespace ProductApi.AutoMappers
{
  public class ProductProfile : Profile
  {
    public ProductProfile(){
      CreateMap<CreateProductDto, Producto>();
      CreateMap<UpdateProductDto, Producto>();
    }
  }
}

using AutoMapper;
using FluentValidation;
using ProductApi.DTOs.ProductoDtos;
using ProductApi.Exceptions;
using ProductApi.Interfaces;
using ProductApi.Models;

namespace ProductApi.Services
{
  public class ProductService : ICommonService<Producto, CreateProductDto, UpdateProductDto>
  {
    private readonly IRepository<Producto> _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(IRepository<Producto> repository, IMapper mapper, IValidator<CreateProductDto> createValidator, IValidator<UpdateProductDto> updateValidator)
    {
      _repository = repository;
      _mapper = mapper;
      _createValidator = createValidator;
      _updateValidator = updateValidator;
    }

    public async Task<IEnumerable<Producto>> Get()
      => await _repository.GetAllAsync();

    public async Task<Producto> GetById(int id)
    {
      var product = await _repository.GetByIdAsync(id);
      if (product is null) throw new HttpResponseException(404, "No existe el producto");
      return product;
    }

    public async Task<Producto> Add(CreateProductDto productDto)
    {
      var result = await _createValidator.ValidateAsync(productDto);
      if (!result.IsValid) throw new HttpResponseException(409, result.Errors, "Verificar los campos");
      ValidateUniqueProductName(productDto.Nombre);

      var product = _mapper.Map<Producto>(productDto);
      await _repository.CreateAsync(product);
      await _repository.SaveAsync();
      return product;
    }

    public async Task<Producto> Update(UpdateProductDto productDto)
    {
      var result = await _updateValidator.ValidateAsync(productDto);
      if (!result.IsValid) throw new HttpResponseException(409, result.Errors, "Verificar los campos");
      ValidateUniqueProductName(productDto.Nombre, productDto.Id);

      var product = await _repository.GetByIdAsync(productDto.Id);
      if (product is null) throw new HttpResponseException(404, "No existe el producto");

      product = _mapper.Map<UpdateProductDto, Producto>(productDto, product);
      await _repository.SaveAsync();
      return product;
    }

    public async Task<Producto> DeleteById(int id)
    {
      var product = await _repository.GetByIdAsync(id);
      if (product is null) throw new HttpResponseException(404, "No existe el producto");
      _repository.Delete(product);
      await _repository.SaveAsync();
      return product;
    }

    /// <summary>
    /// Valida que el nombre del producto sea único.
    /// </summary>
    /// <param name="nombre">Nombre del producto.</param>
    /// <param name="excludeId">
    /// Id del producto a excluir de la validación (usado en actualización).
    /// </param>
    /// <exception cref="HttpResponseException">
    /// Si ya existe un producto con el mismo nombre.
    /// </exception>
    private void ValidateUniqueProductName(string nombre, int? excludeId = null)
    {
      var existingProduct = _repository.SearchElements(p => p.Nombre == nombre).FirstOrDefault();

      if (existingProduct != null && existingProduct.Id != excludeId)
      {
        throw new HttpResponseException(409, "Ya existe un producto con ese nombre");
      }
    }
  }
}

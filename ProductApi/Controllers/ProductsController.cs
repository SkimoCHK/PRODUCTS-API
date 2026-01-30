using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.DTOs.ProductoDtos;
using ProductApi.Interfaces;
using ProductApi.Models;

namespace ProductApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class ProductsController : ControllerBase
  {
    private readonly ICommonService<Producto, CreateProductDto, UpdateProductDto> _service;
    public ProductsController(ICommonService<Producto, CreateProductDto, UpdateProductDto> service)
      => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetProducts()
      => Ok(await _service.Get());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
      => Ok(await _service.GetById(id));

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
      var createdProduct = await _service.Add(dto);
      return Created(nameof(CreateProduct),dto);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductDto dto)
    {
      var updatedProduct = await _service.Update(dto);
      return Ok(updatedProduct);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
      => Ok(await _service.DeleteById(id));
  }
}

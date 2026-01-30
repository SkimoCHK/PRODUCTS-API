using FluentValidation;
using ProductApi.DTOs.ProductoDtos;

namespace ProductApi.Validators
{
  public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
  {
    public UpdateProductValidator()
    {
      RuleFor(x => x.Id)
          .GreaterThan(0)
          .WithMessage("El id debe ser mayor a 0");

      RuleFor(x => x.Nombre)
          .NotEmpty().WithMessage("El nombre no puede estar vacío")
          .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 caracteres")
          .MaximumLength(250).WithMessage("El nombre no puede exceder 250 caracteres");

      RuleFor(x => x.Categoria)
          .NotEmpty().WithMessage("La categoría no puede estar vacía")
          .MinimumLength(3).WithMessage("La categoría debe tener al menos 3 caracteres")
          .MaximumLength(250).WithMessage("La categoría no puede exceder 250 caracteres");

      RuleFor(x => x.Precio)
          .GreaterThanOrEqualTo(0)
          .WithMessage("El precio no puede ser negativo");
    }
  }
}

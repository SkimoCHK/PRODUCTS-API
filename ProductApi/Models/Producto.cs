using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductApi.Models
{
  public class Producto
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MinLength(3)]
    [MaxLength(250)]
    public string Nombre { get; set; }

    [Required]
    public decimal Precio { get; set; }

    [MinLength(3)]
    [MaxLength(250)]
    [Required]
    public string Categoria { get; set; }
  }
}

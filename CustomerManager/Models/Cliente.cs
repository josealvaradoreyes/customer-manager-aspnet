using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerManager.Models;

[Table("Clientes")]
public class Cliente
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Display(Name = "Cédula")]
    [Range(1, 999999999, ErrorMessage = "La cédula debe tener entre 1 y 9 dígitos.")]
    public int Cedula { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El primer apellido es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Primer apellido")]
    public string Apellido1 { get; set; } = string.Empty;

    [Required(ErrorMessage = "El segundo apellido es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Segundo apellido")]
    public string Apellido2 { get; set; } = string.Empty;
}

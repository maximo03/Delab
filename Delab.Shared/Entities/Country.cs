using System.ComponentModel.DataAnnotations;


namespace Delab.Shared.Entities;

    public class Country
    {
    [Key]
    public int CountryId { get; set; }
    
    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puiede ser mayor de {1} caracteres")]
    [Display(Name = "Pais")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puiede ser mayor de {1} caracteres")]
    [Display(Name = "Code Phone")]
    public string? CodPhone { get; set; }

    //relaciones
    public ICollection<State>? States { get; set; } = new List<State>();

}


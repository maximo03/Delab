using System.ComponentModel.DataAnnotations;

namespace Delab.Shared.Entities;

    public class State
    {
    [Key]
    public int SatateId { get; set; }

    public int CountryId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puiede ser mayor de {1} caracteres")]
    [Display(Name = "Depart/Estado")]
    public string Name { get; set; } = null!;

    //relaciones
    public Country?  Country { get; set; }
    public ICollection<City>? Cities { get; set; } = new List<City>();

}


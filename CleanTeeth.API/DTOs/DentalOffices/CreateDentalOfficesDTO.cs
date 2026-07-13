using System.ComponentModel.DataAnnotations;

namespace CleanTeeth.API.DTOs.DentalOffices
{
    public class CreateDentalOfficesDTO
    {
        [StringLength(150)]
        [Required]
        public required string Name { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace CleanTeeth.API.DTOs.DentalOffices
{
    public class UpdateDentalOfficesDTO
    {
        [Required]
        [StringLength(150)]
        public required string Name { get; set; }
    }
}

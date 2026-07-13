using System.ComponentModel.DataAnnotations;

namespace CleanTeeth.API.DTOs.Patients
{
    public class CreatePatientsDTO
    {
 
        public   string Name { get; set; }

        [Required] 
        [StringLength(254)] 
        [EmailAddress] 
        public required string Email { get; set; }
    }
}

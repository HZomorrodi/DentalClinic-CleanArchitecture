using CleanTeeth.Domain.Entities;
namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail
{
    public static class MapperExtensions
    {
        public static GetDentalOfficeDetailDTO ToDTO(this DentalOffice dentalOffice)
        {
            return new GetDentalOfficeDetailDTO
            {
                Id = dentalOffice.Id,
                Name = dentalOffice.Name,
            };
        }
    }
}

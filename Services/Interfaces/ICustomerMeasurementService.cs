using WebTailor.Api.Dtos;

namespace Web.Tailor.Services.Interfaces;

public interface ICustomerMeasurementService
{
    Task<CustomerMeasurementProfileResponseDto>
        CreateProfileAsync(
            string userId,
            SaveCustomerMeasurementProfileDto dto);

    Task<List<CustomerMeasurementProfileResponseDto>>
        GetCustomerProfilesAsync(
            string userId,
            string customerId);

    Task<CustomerMeasurementProfileResponseDto>
        GetProfileByIdAsync(
            string userId,
            int profileId);

    Task<CustomerMeasurementProfileResponseDto>
        UpdateProfileAsync(
            string userId,
            int profileId,
            SaveCustomerMeasurementProfileDto dto);
}
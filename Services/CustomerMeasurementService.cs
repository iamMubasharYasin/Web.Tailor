using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Web.Tailor.Services.Interfaces;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class CustomerMeasurementService
    : ICustomerMeasurementService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public CustomerMeasurementService(
        AppDbContext db,
        UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Verify approved tailor
    private async Task<TailorProfile> GetTailorAsync(
        string userId)
    {
        var tailor = await _db.tbl_TailorProfile
            .FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (tailor == null)
        {
            throw new UnauthorizedAccessException(
                "Approved tailor account required.");
        }

        return tailor;
    }

    // Verify registered customer
    private async Task<AppUser> GetCustomerAsync(
        string customerId)
    {
        var customer = await _userManager
            .FindByIdAsync(customerId);

        if (customer == null ||
            !await _userManager.IsInRoleAsync(
                customer, "Customer"))
        {
            throw new KeyNotFoundException(
                "Customer not found.");
        }

        return customer;
    }

    // Validate measurements
    private static void ValidateMeasurements(
        List<MeasurementValueDto> measurements)
    {
        if (measurements == null ||
            measurements.Count == 0 ||
            measurements.Count > 100)
        {
            throw new ArgumentException(
                "Profile must contain 1 to 100 measurements.");
        }

        var names = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var measurement in measurements)
        {
            if (measurement == null ||
                string.IsNullOrWhiteSpace(
                    measurement.MeasurementName))
            {
                throw new ArgumentException(
                    "Measurement name is required.");
            }

            if (!names.Add(
                measurement.MeasurementName.Trim()))
            {
                throw new ArgumentException(
                    "Duplicate measurements are not allowed.");
            }

            if (measurement.MeasurementValue < 0.01m ||
                measurement.MeasurementValue > 1000m)
            {
                throw new ArgumentException(
                    "Invalid measurement value.");
            }

            if (measurement.Unit != "Inches" &&
                measurement.Unit != "Centimeters")
            {
                throw new ArgumentException(
                    "Invalid measurement unit.");
            }
        }
    }

    // Create measurement profile
    public async Task<CustomerMeasurementProfileResponseDto>
        CreateProfileAsync(
            string userId,
            SaveCustomerMeasurementProfileDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        await GetCustomerAsync(dto.CustomerId);

        ValidateMeasurements(dto.Measurements);

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var profile = new CustomerMeasurementProfile
        {
            TailorProfileId = tailor.Id,
            CustomerId = dto.CustomerId,
            ProfileName = dto.ProfileName.Trim(),
            GarmentType = dto.GarmentType.Trim(),
            Notes = dto.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Set<CustomerMeasurementProfile>()
            .Add(profile);

        await _db.SaveChangesAsync();

        foreach (var measurement in dto.Measurements)
        {
            var value = new CustomerMeasurementValue
            {
                CustomerMeasurementProfileId = profile.Id,
                MeasurementName =
                    measurement.MeasurementName.Trim(),
                MeasurementValue =
                    measurement.MeasurementValue,
                Unit = measurement.Unit,
                CreatedAt = DateTime.UtcNow
            };

            _db.Set<CustomerMeasurementValue>()
                .Add(value);
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapProfileAsync(profile);
    }

    // Get all profiles of a customer
    public async Task<
        List<CustomerMeasurementProfileResponseDto>>
        GetCustomerProfilesAsync(
            string userId,
            string customerId)
    {
        var tailor = await GetTailorAsync(userId);

        var profiles = await _db
            .Set<CustomerMeasurementProfile>()
            .AsNoTracking()
            .Where(p =>
                p.TailorProfileId == tailor.Id &&
                p.CustomerId == customerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        var result =
            new List<CustomerMeasurementProfileResponseDto>();

        foreach (var profile in profiles)
        {
            result.Add(
                await MapProfileAsync(profile));
        }

        return result;
    }

    // Get specific profile
    public async Task<CustomerMeasurementProfileResponseDto>
        GetProfileByIdAsync(
            string userId,
            int profileId)
    {
        var tailor = await GetTailorAsync(userId);

        var profile = await _db
            .Set<CustomerMeasurementProfile>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.Id == profileId &&
                p.TailorProfileId == tailor.Id);

        if (profile == null)
        {
            throw new KeyNotFoundException(
                "Measurement profile not found.");
        }

        return await MapProfileAsync(profile);
    }

    // Update measurement profile
    public async Task<CustomerMeasurementProfileResponseDto>
        UpdateProfileAsync(
            string userId,
            int profileId,
            SaveCustomerMeasurementProfileDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        ValidateMeasurements(dto.Measurements);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var profile = await _db
            .Set<CustomerMeasurementProfile>()
            .FirstOrDefaultAsync(p =>
                p.Id == profileId &&
                p.TailorProfileId == tailor.Id);

        if (profile == null)
        {
            throw new KeyNotFoundException(
                "Measurement profile not found.");
        }

        if (profile.CustomerId != dto.CustomerId)
        {
            throw new ArgumentException(
                "Customer cannot be changed.");
        }

        profile.ProfileName = dto.ProfileName.Trim();
        profile.GarmentType = dto.GarmentType.Trim();
        profile.Notes = dto.Notes?.Trim();
        profile.UpdatedAt = DateTime.UtcNow;

        // Remove previous measurements
        await _db.Set<CustomerMeasurementValue>()
            .Where(m =>
                m.CustomerMeasurementProfileId == profileId)
            .ExecuteDeleteAsync();

        // Save updated measurements
        foreach (var measurement in dto.Measurements)
        {
            var value = new CustomerMeasurementValue
            {
                CustomerMeasurementProfileId = profile.Id,
                MeasurementName =
                    measurement.MeasurementName.Trim(),
                MeasurementValue =
                    measurement.MeasurementValue,
                Unit = measurement.Unit,
                CreatedAt = DateTime.UtcNow
            };

            _db.Set<CustomerMeasurementValue>()
                .Add(value);
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapProfileAsync(profile);
    }

    // Map entity to response DTO
    private async Task<CustomerMeasurementProfileResponseDto>
        MapProfileAsync(
            CustomerMeasurementProfile profile)
    {
        AppUser? customer = null;

        if (!string.IsNullOrWhiteSpace(profile.CustomerId))
        {
            customer = await _userManager
                .FindByIdAsync(profile.CustomerId);
        }

        var measurements = await _db
            .Set<CustomerMeasurementValue>()
            .AsNoTracking()
            .Where(m =>
                m.CustomerMeasurementProfileId == profile.Id)
            .OrderBy(m => m.Id)
            .Select(m => new MeasurementValueDto
            {
                MeasurementName = m.MeasurementName,
                MeasurementValue = m.MeasurementValue,
                Unit = m.Unit
            })
            .ToListAsync();

        return new CustomerMeasurementProfileResponseDto
        {
            Id = profile.Id,
            TailorProfileId = profile.TailorProfileId,
            CustomerId = profile.CustomerId,
            CustomerName = customer?.DisplayName,
            ProfileName = profile.ProfileName,
            GarmentType = profile.GarmentType,
            Notes = profile.Notes,
            CreatedAt = profile.CreatedAt,
            UpdatedAt = profile.UpdatedAt,
            Measurements = measurements
        };
    }
}
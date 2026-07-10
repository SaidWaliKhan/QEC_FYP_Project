namespace Qec.Application.Address.DTOs;

public record UpdateAddressDto(
    int Id,
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);
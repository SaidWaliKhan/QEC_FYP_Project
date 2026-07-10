namespace Qec.Application.Address.DTOs;

public record AddressDto(
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);
namespace Qec.Application.Address.DTOs;

public record AddressResponseDto(
    int Id,
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);
using EmilyShowroom.Application.DTOs.Customers;

namespace EmilyShowroom.Application.Interfaces.Services;

public interface ICustomerService
{
    Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CustomerDto> CreateAsync(CreateCustomerDto request, CancellationToken cancellationToken = default);
    Task<ContactMessageDto> CreateContactMessageAsync(CreateContactMessageDto request, CancellationToken cancellationToken = default);
}

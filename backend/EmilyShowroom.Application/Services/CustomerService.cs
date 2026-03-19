using AutoMapper;
using EmilyShowroom.Application.Common;
using EmilyShowroom.Application.DTOs.Customers;
using EmilyShowroom.Application.Interfaces.Persistence;
using EmilyShowroom.Application.Interfaces.Services;
using EmilyShowroom.Domain.Entities;

namespace EmilyShowroom.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CustomerService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _unitOfWork.Customers.GetCustomersWithDetailsAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<CustomerDto>>(customers.OrderBy(item => item.FirstName).ToList());
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto request, CancellationToken cancellationToken = default)
    {
        var existingCustomer = await _unitOfWork.Customers.GetByEmailAsync(request.Email, cancellationToken);
        if (existingCustomer is not null)
        {
            throw new BadRequestException("Customer email already exists.");
        }

        var customer = _mapper.Map<Customer>(request);
        await _unitOfWork.Customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var customers = await GetAllAsync(cancellationToken);
        return customers.First(item => item.Id == customer.Id);
    }

    public async Task<ContactMessageDto> CreateContactMessageAsync(CreateContactMessageDto request, CancellationToken cancellationToken = default)
    {
        var message = _mapper.Map<ContactMessage>(request);
        await _unitOfWork.ContactMessages.AddAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ContactMessageDto>(message);
    }
}

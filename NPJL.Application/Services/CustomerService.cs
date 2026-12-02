using NPJL.Application.DTOs.Customers;
using NPJL.Application.Interfaces;
using NPJL.Domain.Entities;

namespace NPJL.Application.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        // Kontrollerar om e-postadressen redan används
        public async Task<bool> EmailExistsAsync(string email)
        {
            var customer = await _customerRepository.GetByEmailAsync(email);

            return customer != null;
        }
        // Hämtar en kund med tillhörande kontakt- och betalningsuppgifter.
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _customerRepository.GetByIdAsync(id);
        }
        public async Task UpdateProfileAsync(int customerId, UpdateCustomerProfileDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName)
                || string.IsNullOrWhiteSpace(dto.LastName)
                || string.IsNullOrWhiteSpace(dto.Telephone)
                || string.IsNullOrWhiteSpace(dto.Address))
            {
                throw new ArgumentException("All fields are required");
            }

            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new Exception("Can not find customer");
            var contact = customer.ContactInfos.FirstOrDefault()
                ?? throw new Exception("Can not find contact information");

            customer.FirstName = dto.FirstName.Trim();
            customer.LastName = dto.LastName.Trim();
            contact.Telephone = dto.Telephone.Trim();
            contact.Address = dto.Address.Trim();

            await _customerRepository.UpdateAsync(customer);
        }

        public async Task<CustomerDto> GetProfileByEmailAsync(string email)
        {
            var customer = await _customerRepository.GetByEmailAsync(email)
                ?? throw new Exception("Can not find customer");
            var customerWithDetails = await _customerRepository.GetByIdAsync(customer.Id)
                ?? throw new Exception("Can not find Customer");
            var contact = customerWithDetails.ContactInfos.FirstOrDefault();
            return new CustomerDto
            {
                Id = customerWithDetails.Id,
                FirstName = customerWithDetails.FirstName,
                LastName = customerWithDetails.LastName,
                ContactInfo = contact == null ? null : new ContactInfoDto()
                {
                    Address = contact.Address,
                    Email = contact.Email,
                    Telephone = contact.Telephone
                },

            };

        }
        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();

            return customers
                .Where(c => c.IsActive)
                .OrderBy(c => c.Id)
                .Select(ToDto)
                .ToList();
        }

        public async Task<CustomerDto?> GetProfileByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            return customer == null ? null : ToDto(customer);
        }

        public async Task<IReadOnlyList<CustomerSearchResultDto>> SearchCustomersAsync(string query)
        {
            var splitQueryParts = query.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            var matchingCustomers = await _customerRepository.SearchCustomersAsync(splitQueryParts);

            List<CustomerSearchResultDto> customerSearchResultDtos = new();

            foreach (var matchingCustomer in matchingCustomers)
            {
                CustomerSearchResultDto customerSearchResultDto = new CustomerSearchResultDto();

                customerSearchResultDto.Id = matchingCustomer.Id;

                if (matchingCustomer.IsCompany)
                    customerSearchResultDto.Name = matchingCustomer.CompanyName ?? "Company name N/A";
                else
                    customerSearchResultDto.Name = matchingCustomer.FirstName + " " + matchingCustomer.LastName;

                customerSearchResultDto.Emails = matchingCustomer.ContactInfos
                                                    .Select(c => c.Email)
                                                    .ToList();

                customerSearchResultDtos.Add(customerSearchResultDto);
            }

            return customerSearchResultDtos;
        }

        public async Task DeactivateAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id)
                ?? throw new Exception("Can not find customer");

            customer.IsActive = false;

            await _customerRepository.UpdateAsync(customer);
        }

        private static CustomerDto ToDto(Customer customer)
        {
            var contact = customer.ContactInfos.FirstOrDefault();

            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                ContactInfo = contact == null ? null : new ContactInfoDto
                {
                    Address = contact.Address,
                    Email = contact.Email,
                    Telephone = contact.Telephone
                }
            };
        }
    }
}

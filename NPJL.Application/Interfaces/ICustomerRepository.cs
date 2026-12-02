using NPJL.Domain.Entities;

namespace NPJL.Application.Interfaces
{
    // Repository för hantering av kunder.
    // Ärver gemensamma CRUD-operationer från IRepository.
    public interface ICustomerRepository : IRepository<Customer>
    {
        // Hämtar en kund via kundens e-postadress.
        Task<Customer?> GetByEmailAsync(string email);
        Task<IReadOnlyList<Customer>> SearchCustomersAsync(string[] splitQueryParts);
    }

}

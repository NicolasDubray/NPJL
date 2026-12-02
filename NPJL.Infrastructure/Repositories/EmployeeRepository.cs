using NPJL.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using NPJL.Application.Interfaces;
using NPJL.Infrastructure.Persistence;

namespace NPJL.Infrastructure.Repositories
{
    // Repository för hantering av anställda.
    // Implementerar IEmployeeRepository och dess CRUD-operationer.
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hämtar samtliga anställda.
        public async Task<IReadOnlyList<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .ToListAsync();
        }

        // Hämtar en anställd via dennes ID.
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // Hämtar samtliga aktiva anställda.
        public async Task<IReadOnlyList<Employee>> GetAllActiveAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .Where(e => e.IsActive)
                .ToListAsync();
        }

        // Hämtar en anställd via personnummer.
        public async Task<Employee?> GetBySSNAsync(string ssn)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.SSN == ssn);
        }

        // Registrerar en ny anställd.
        public async Task<Employee> CreateAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);

            return employee;
        }

        // Uppdaterar en befintlig anställd.
        public Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);

            return Task.CompletedTask;
        }

        // Tar bort en anställd via dennes ID.
        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }
        }
        // Hämtar en anställd med tillhörande information.
        public async Task<Employee?> GetWithDetailsByIdAsync(int id)
        {
            return await _context.Employees
                .AsNoTracking()
                .Include(e => e.Employments)
                .Include(e => e.ContactInfos)
                .Include(e => e.BankInfos)
                .Include(e => e.Salaries)
                .Include(e => e.Absentisms)
                .Include(e => e.TimeReports)
                .Include(e => e.TeamEmployees)
                    .ThenInclude(te => te.Team)
                        .ThenInclude(t => t.BookingTeams)
                            .ThenInclude(bt => bt.Booking)
                                .ThenInclude(b => b.Customer)
                .FirstOrDefaultAsync(e => e.Id == id);
        }
        // Sparar genomförda ändringar i databasen.
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Employee>> SearchEmployeesAsync(string[] splitQueryParts)
        {
            IQueryable<Employee> matchingEmployees = _context.Employees;
            foreach (var splitQueryPart in splitQueryParts)
            {
                matchingEmployees = matchingEmployees
                    .Where(e =>
                        e.IsActive && 
                        (e.ContactInfos.Any(i => i.Email.Contains(splitQueryPart)) ||
                        e.FirstName.Contains(splitQueryPart) ||
                        e.LastName.Contains(splitQueryPart))
                    )
                    .Include(e => e.ContactInfos);
            }

            return await matchingEmployees.ToListAsync();
        }
    }
}

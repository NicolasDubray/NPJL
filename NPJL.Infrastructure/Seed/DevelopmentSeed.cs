
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NPJL.Domain.Entities;
using NPJL.Domain.Enums;
using NPJL.Infrastructure.Identity;
using NPJL.Infrastructure.Persistence;

namespace NPJL.Infrastructure.Seed
{
    public static class DevelopmentSeed
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var services = scope.ServiceProvider;

            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.MigrateAsync();

            // 1. Identity roles
            await SeedRolesAsync(roleManager);

            // 2. Employees
            await SeedEmployeesAsync(context);

            // 3. Salaries
            await SeedSalariesAsync(context);

            // 4. Absentisms
            await SeedAbsentismsAsync(context);

            // 5. Employee contact and bank information
            await SeedEmployeeContactAndBankInfoAsync(context);

            // 6. Employee Identity accounts
            await SeedEmployeeIdentityAsync(context, userManager);

            // 7. Customers
            await SeedCustomersAsync(context);

            // 8. Customer contact and payment details
            await SeedCustomerContactAndPaymentDetailsAsync(context);

            // 9. Customer Identity accounts
            await SeedCustomerIdentityAsync(context, userManager);

            // 10. Bookings
            await SeedBookingsAsync(context);

            // 11. Scheduled assignments
            await SeedScheduledAssignmentsAsync(context);
        }

        private static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                "Customer",
                "Employee",
                "Administrator"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            result.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Failed to create role '{role}': {errors}");
                    }
                }
            }
        }

        // Seeds the seven employees used by the development environment.
        private static async Task SeedEmployeesAsync(
            ApplicationDbContext context)
        {
            var employees = new List<Employee>
            {
                new()
                {
                    FirstName = "Anders",
                    LastName = "Andersson",
                    SSN = "198001010001",
                    IsActive = true,
                    VacationDays = 23
                },

                new()
                {
                    FirstName = "Sandra",
                    LastName = "Gustavsson",
                    SSN = "198202020002",
                    IsActive = true,
                    VacationDays = 25
                },

                new()
                {
                    FirstName = "Ture",
                    LastName = "Svangård",
                    SSN = "199003030003",
                    IsActive = true,
                    VacationDays = 12
                },

                new()
                {
                    FirstName = "Erik",
                    LastName = "Lindström",
                    SSN = "198404040004",
                    IsActive = true,
                    VacationDays = 28
                },

                new()
                {
                    FirstName = "Maria",
                    LastName = "Berg",
                    SSN = "198505050005",
                    IsActive = true,
                    VacationDays = 18
                },

                new()
                {
                    FirstName = "Johan",
                    LastName = "Ek",
                    SSN = "198606060006",
                    IsActive = true,
                    VacationDays = 30
                },

                new()
                {
                    FirstName = "Karin",
                    LastName = "Holm",
                    SSN = "198707070007",
                    IsActive = true,
                    VacationDays = 7
                }
            };

            foreach (var employee in employees)
            {
                var existingEmployee = await context.Employees
                    .AnyAsync(e => e.SSN == employee.SSN);

                if (!existingEmployee)
                {
                    context.Employees.Add(employee);
                }
            }
            

            await context.SaveChangesAsync();
        }
        
        private static async Task SeedSalariesAsync(ApplicationDbContext context)
        {
            var salaryData = new List<(string SSN, decimal Amount, DateTime ValidFrom, DateTime? ValidTo)>
    {
        // Anders Andersson
        ("198001010001", 32000m, new DateTime(2026, 8, 1), new DateTime(2026, 12, 31)),
        ("198001010001", 34000m, new DateTime(2027, 1, 1), null),

        // Sandra Gustavsson
        ("198202020002", 31500m, new DateTime(2026, 8, 1), new DateTime(2026, 12, 31)),
        ("198202020002", 33500m, new DateTime(2027, 1, 1), null),

        // Ture Svangård
        ("199003030003", 28000m, new DateTime(2026, 8, 1), new DateTime(2026, 12, 31)),
        ("199003030003", 29500m, new DateTime(2027, 1, 1), null),

        // Remaining employees
        ("198404040004", 35000m, new DateTime(2026, 8, 1), null),
        ("198505050005", 33000m, new DateTime(2026, 8, 1), null),
        ("198606060006", 36000m, new DateTime(2026, 8, 1), null),
        ("198707070007", 27500m, new DateTime(2026, 8, 1), null)
    };

            // Validate the seed data before adding anything.
            foreach (var employeeGroup in salaryData.GroupBy(s => s.SSN))
            {
                var orderedSalaries = employeeGroup
                    .OrderBy(s => s.ValidFrom)
                    .ToList();

                for (int i = 0; i < orderedSalaries.Count - 1; i++)
                {
                    var current = orderedSalaries[i];
                    var next = orderedSalaries[i + 1];

                    if (current.ValidTo == null || current.ValidTo >= next.ValidFrom)
                    {
                        throw new InvalidOperationException(
                            $"Overlapping salary periods found in seed data for SSN {employeeGroup.Key}.");
                    }
                }
            }

            foreach (var data in salaryData)
            {
                var employee = await context.Employees
                    .FirstOrDefaultAsync(e => e.SSN == data.SSN);

                if (employee == null)
                {
                    throw new InvalidOperationException(
                        $"Employee with SSN {data.SSN} was not found.");
                }

                // Check whether this salary period already exists.
                var existingSalary = await context.Salaries.AnyAsync(s =>
                    s.EmployeeId == employee.Id &&
                    s.ValidFrom == data.ValidFrom &&
                    s.ValidTo == data.ValidTo);

                if (existingSalary)
                {
                    continue;
                }

                // Check for overlapping salary periods in the database.
                var overlappingSalary = await context.Salaries.AnyAsync(s =>
                    s.EmployeeId == employee.Id &&
                    s.ValidFrom <= (data.ValidTo ?? DateTime.MaxValue) &&
                    (s.ValidTo == null || s.ValidTo >= data.ValidFrom));

                if (overlappingSalary)
                {
                    throw new InvalidOperationException(
                        $"Overlapping salary period detected for employee " +
                        $"{employee.FirstName} {employee.LastName}.");
                }

                context.Salaries.Add(new Salary
                {
                    EmployeeId = employee.Id,
                    Amount = data.Amount,
                    ValidFrom = data.ValidFrom,
                    ValidTo = data.ValidTo
                });
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedAbsentismsAsync(ApplicationDbContext context)
        {
            var absentismData = new List<(string SSN, DateTime StartTime, DateTime EndTime, AbsentismType Type)>
    {
        // Anders Andersson
        ("198001010001", new DateTime(2026, 9, 14), new DateTime(2026, 9, 16), AbsentismType.Sick),
        ("198001010001", new DateTime(2027, 7, 12), new DateTime(2027, 7, 23), AbsentismType.Vacation),

        // Sandra Gustavsson
        ("198202020002", new DateTime(2026, 10, 5), new DateTime(2026, 10, 7), AbsentismType.CareOfSickChild),
        ("198202020002", new DateTime(2027, 3, 8), new DateTime(2027, 3, 12), AbsentismType.Vacation),

        // Ture Svangård
        ("199003030003", new DateTime(2026, 11, 9), new DateTime(2026, 11, 11), AbsentismType.Sick),
        ("199003030003", new DateTime(2026, 11, 23), new DateTime(2026, 11, 24), AbsentismType.Sick),
        ("199003030003", new DateTime(2027, 7, 5), new DateTime(2027, 7, 16), AbsentismType.Vacation),

        // Erik Lindström
        ("198404040004", new DateTime(2026, 9, 21), new DateTime(2026, 9, 25), AbsentismType.Vacation),
        ("198404040004", new DateTime(2026, 11, 2), new DateTime(2026, 11, 4), AbsentismType.Sick),

        // Maria Berg
        ("198505050005", new DateTime(2026, 10, 12), new DateTime(2026, 10, 16), AbsentismType.Vacation),
        ("198505050005", new DateTime(2026, 11, 16), new DateTime(2026, 11, 17), AbsentismType.CareOfSickChild),

        // Johan Ek
        ("198606060006", new DateTime(2026, 9, 7), new DateTime(2026, 9, 9), AbsentismType.Sick),
        ("198606060006", new DateTime(2027, 6, 21), new DateTime(2027, 7, 2), AbsentismType.Vacation),

        // Karin Holm
        ("198707070007", new DateTime(2026, 10, 19), new DateTime(2026, 10, 23), AbsentismType.Vacation),
        ("198707070007", new DateTime(2026, 11, 9), new DateTime(2026, 11, 10), AbsentismType.Sick)
    };

            // Validate the seed data before adding anything.
            foreach (var employeeGroup in absentismData.GroupBy(a => a.SSN))
            {
                var orderedAbsentisms = employeeGroup
                    .OrderBy(a => a.StartTime)
                    .ToList();

                for (int i = 0; i < orderedAbsentisms.Count - 1; i++)
                {
                    var current = orderedAbsentisms[i];
                    var next = orderedAbsentisms[i + 1];

                    if (current.EndTime > next.StartTime)
                    {
                        throw new InvalidOperationException(
                            $"Overlapping absentism periods found in seed data for SSN {employeeGroup.Key}.");
                    }
                }
            }

            foreach (var data in absentismData)
            {
                if (data.EndTime <= data.StartTime)
                {
                    throw new InvalidOperationException(
                        $"Invalid absentism period for SSN {data.SSN}.");
                }

                var employee = await context.Employees
                    .FirstOrDefaultAsync(e => e.SSN == data.SSN);

                if (employee == null)
                {
                    throw new InvalidOperationException(
                        $"Employee with SSN {data.SSN} was not found.");
                }

                // Check whether this exact absence already exists.
                var existingAbsentism = await context.Absentisms.AnyAsync(a =>
                    a.EmployeeId == employee.Id &&
                    a.StartTime == data.StartTime &&
                    a.EndTime == data.EndTime &&
                    a.Type == data.Type);

                if (existingAbsentism)
                {
                    continue;
                }

                // Check for overlapping periods in the database.
                var overlappingAbsentism = await context.Absentisms.AnyAsync(a =>
                    a.EmployeeId == employee.Id &&
                    a.StartTime < data.EndTime &&
                    a.EndTime > data.StartTime);

                if (overlappingAbsentism)
                {
                    throw new InvalidOperationException(
                        $"Overlapping absentism detected for employee " +
                        $"{employee.FirstName} {employee.LastName}.");
                }

                context.Absentisms.Add(new Absentism
                {
                    EmployeeId = employee.Id,
                    StartTime = data.StartTime,
                    EndTime = data.EndTime,
                    Type = data.Type
                });
            }
            
            await context.SaveChangesAsync();
        }

        private static async Task SeedEmployeeContactAndBankInfoAsync(
            ApplicationDbContext context)
        {
            var employeeData = new List<(string SSN, string Email, string Address, string Telephone, string BankName, string BankAccountNumber, string ClearingNumber)>
    {
        ("198001010001", "Anders.A@NPJL.com", "Skogsvägen 14, Uddevalla", "070-111 11 01", "Svenska banken", "000000000001", "0001"),
        ("198202020002", "Sandra.G@NPJL.com", "Björkvägen 22, Trollhättan", "070-111 11 02", "Nordea Banken", "000000000002", "0002"),
        ("199003030003", "Ture.S@NPJL.com", "Ängsvägen 8, Vänersborg", "070-111 11 03", "Svenska banken", "000000000003", "0003"),
        ("198404040004", "Erik.L@NPJL.com", "Parkgatan 19, Göteborg", "070-111 11 04", "BluffOBog Banken", "000000000004", "0004"),
        ("198505050005", "Maria.B@NPJL.com", "Storgatan 31, Lysekil", "070-111 11 05", "Svenska banken", "000000000005", "0005"),
        ("198606060006", "Johan.E@NPJL.com", "Kustvägen 5, Orust", "070-111 11 06", "BluffOBog Banken", "000000000006", "0006"),
        ("198707070007", "Karin.H@NPJL.com", "Lindvägen 12, Munkedal", "070-111 11 07", "Svenska banken", "000000000007", "0007")
    };

            foreach (var data in employeeData)
            {
                var employee = await context.Employees
                    .FirstOrDefaultAsync(e => e.SSN == data.SSN);

                if (employee == null)
                {
                    throw new InvalidOperationException(
                        $"Employee with SSN {data.SSN} was not found.");
                }

                // Check whether employee contact information already exists.
                var existingContactInfo = await context.ContactInfos
                    .AnyAsync(c => c.EmployeeId == employee.Id);

                if (!existingContactInfo)
                {
                    context.ContactInfos.Add(new ContactInfo
                    {
                        EmployeeId = employee.Id,
                        CustomerId = null,
                        Address = data.Address,
                        Telephone = data.Telephone,
                        Email = data.Email
                    });
                }

                // Check whether employee bank information already exists.
                var existingBankInfo = await context.BankInfos
                    .AnyAsync(b => b.EmployeeId == employee.Id);

                if (!existingBankInfo)
                {
                    context.BankInfos.Add(new BankInfo
                    {
                        EmployeeId = employee.Id,
                        AccountHolderName = $"{employee.FirstName} {employee.LastName}",
                        AccountHolderType = AccountHolderType.Individual,
                        BankName = data.BankName,
                        BankAccountNumber = data.BankAccountNumber,
                        ClearingNumber = data.ClearingNumber
                    });
                }
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedEmployeeIdentityAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            var employeeAccounts = new List<(string SSN, string Email, string Password, string[] Roles)>
    {
        ("198001010001", "Anders.A@NPJL.com", "Anders.A1!", new[] { "Employee", "Administrator" }),
        ("198202020002", "Sandra.G@NPJL.com", "Sandra.G1!", new[] { "Employee", "Administrator" }),
        ("199003030003", "Ture.S@NPJL.com", "Ture.S1!", new[] { "Employee" }),
        ("198404040004", "Erik.L@NPJL.com", "Erik.L1!", new[] { "Employee" }),
        ("198505050005", "Maria.B@NPJL.com", "Maria.B1!", new[] { "Employee" }),
        ("198606060006", "Johan.E@NPJL.com", "Johan.E1!", new[] { "Employee" }),
        ("198707070007", "Karin.H@NPJL.com", "Karin.H1!", new[] { "Employee" })
    };

            foreach (var accountData in employeeAccounts)
            {
                var employee = await context.Employees
                    .FirstOrDefaultAsync(e => e.SSN == accountData.SSN);

                if (employee == null)
                {
                    throw new InvalidOperationException(
                        $"Employee with SSN {accountData.SSN} was not found.");
                }

                // Check whether an Identity account already exists for this employee.
                var existingUser = await userManager.Users
                    .FirstOrDefaultAsync(u => u.EmployeeId == employee.Id);

                if (existingUser == null)
                {
                    // Check whether the email is already used by another account.
                    existingUser = await userManager.FindByEmailAsync(accountData.Email);

                    if (existingUser != null)
                    {
                        throw new InvalidOperationException(
                            $"Identity account {accountData.Email} already exists but is not linked to the expected employee.");
                    }

                    var newUser = new ApplicationUser
                    {
                        UserName = accountData.Email,
                        Email = accountData.Email,
                        EmailConfirmed = true,
                        EmployeeId = employee.Id,
                        CustomerId = null
                    };

                    var createResult = await userManager.CreateAsync(
                        newUser,
                        accountData.Password);

                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            createResult.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Failed to create Identity account {accountData.Email}: {errors}");
                    }

                    existingUser = newUser;
                }

                // Ensure that the account has all required roles.
                foreach (var role in accountData.Roles)
                {
                    if (!await userManager.IsInRoleAsync(existingUser, role))
                    {
                        var roleResult = await userManager.AddToRoleAsync(
                            existingUser,
                            role);

                        if (!roleResult.Succeeded)
                        {
                            var errors = string.Join(
                                ", ",
                                roleResult.Errors.Select(e => e.Description));

                            throw new InvalidOperationException(
                                $"Failed to assign role '{role}' to {accountData.Email}: {errors}");
                        }
                    }
                }
            }
        }

        private static async Task SeedCustomersAsync(ApplicationDbContext context)
        {
            var customers = new List<Customer>
    {
        // Demo customer 1
        new()
        {
            FirstName = "Anita",
            LastName = "Skog",
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        // Demo customer 2
        new()
        {
            FirstName = "Göran",
            LastName = "Rost",
            
            IsActive = true,
            IsCompany = true,
            CompanyName = "Görans Katthem"
        },

        // Administrative test customers
        new()
        {
            FirstName = "Lars",
            LastName = "Nyberg",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Eva",
            LastName = "Sund",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Per",
            LastName = "Björk",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Anna",
            LastName = "Lund",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Oskar",
            LastName = "Dahl",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Helena",
            LastName = "Åberg",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Magnus",
            LastName = "Falk",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        },

        new()
        {
            FirstName = "Sofia",
            LastName = "Gran",
            
            IsActive = true,
            IsCompany = false,
            CompanyName = null
        }
    };

            foreach (var customer in customers)
            {
                var existingCustomer = await context.Customers
                    .AnyAsync(c =>
                        c.FirstName == customer.FirstName &&
                        c.LastName == customer.LastName);

                if (!existingCustomer)
                {
                    context.Customers.Add(customer);
                }
            }

            await context.SaveChangesAsync();
        }
        
        private static async Task SeedCustomerContactAndPaymentDetailsAsync(
            ApplicationDbContext context)
        {
            var customerData = new List<(string FirstName, string LastName, string Email, string Address, string Telephone, string PaymentMethod, string PaymentReference)>
    {
        ("Anita", "Skog", "Anita.S@Hotmail.com", "Tallvägen 18, Uddevalla", "070-222 22 01", "Bankgiro", "BG-TEST-1001"),
        ("Göran", "Rost", "Goran@Katthem.com", "Kattvägen 5, Trollhättan", "070-222 22 02", "Faktura", "KATT-TEST-1002"),
        ("Lars", "Nyberg", "Lars.N@Yahoo.com", "Björkvägen 10, Uddevalla", "070-222 22 03", "Bankgiro", "BG-TEST-1003"),
        ("Eva", "Sund", "Eva.S@Hotmail.com", "Parkvägen 22, Vänersborg", "070-222 22 04", "Swish", "SWISH-TEST-1004"),
        ("Per", "Björk", "Per.B@Bjork.com", "Storgatan 14, Göteborg", "070-222 22 05", "Bankgiro", "BG-TEST-1005"),
        ("Anna", "Lund", "Anna.L@Yahoo.com", "Ängsvägen 7, Lysekil", "070-222 22 06", "Swish", "SWISH-TEST-1006"),
        ("Oskar", "Dahl", "Oskar.D@Yahoo.com", "Kustvägen 9, Orust", "070-222 22 07", "Bankgiro", "BG-TEST-1007"),
        ("Helena", "Åberg", "Helena.A@AOL.com", "Lindvägen 16, Munkedal", "070-222 22 08", "Faktura", "HELENA-TEST-1008"),
        ("Magnus", "Falk", "Magnus.F@AOL.com", "Skolgatan 3, Uddevalla", "070-222 22 09", "Swish", "SWISH-TEST-1009"),
        ("Sofia", "Gran", "Sofia.G@Yahoo.com", "Rosenvägen 12, Trollhättan", "070-222 22 10", "Bankgiro", "BG-TEST-1010")
    };

            foreach (var data in customerData)
            {
                var customer = await context.Customers
                    .FirstOrDefaultAsync(c =>
                        c.FirstName == data.FirstName &&
                        c.LastName == data.LastName);

                if (customer == null)
                {
                    throw new InvalidOperationException(
                        $"Customer {data.FirstName} {data.LastName} was not found.");
                }

                // Check whether customer contact information already exists.
                var existingContactInfo = await context.ContactInfos
                    .AnyAsync(c => c.CustomerId == customer.Id);

                if (!existingContactInfo)
                {
                    context.ContactInfos.Add(new ContactInfo
                    {
                        CustomerId = customer.Id,
                        EmployeeId = null,
                        Address = data.Address,
                        Telephone = data.Telephone,
                        Email = data.Email
                    });
                }

                // Check whether payment details already exist.
                var existingPaymentDetails = await context.PaymentDetails
                    .AnyAsync(p => p.CustomerId == customer.Id);

                if (!existingPaymentDetails)
                {
                    context.PaymentDetails.Add(new PaymentDetails
                    {
                        CustomerId = customer.Id,
                        PaymentMethod = data.PaymentMethod,
                        PaymentReference = data.PaymentReference,
                        IsActive = true
                    });
                }
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedCustomerIdentityAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            var customerAccounts = new List<(string FirstName, string LastName, string Password)>
    {
        ("Anita", "Skog", "Anita.S1!"),
        ("Göran", "Rost", "Göran.R1!"),
        ("Lars", "Nyberg", "Lars.N1!"),
        ("Eva", "Sund", "EEEva.S1!"),
        ("Per", "Björk", "PPPer.B1!"),
        ("Anna", "Lund", "Anna.L1!"),
        ("Oskar", "Dahl", "Oskar.D1!"),
        ("Helena", "Åberg", "Helena.A1!"),
        ("Magnus", "Falk", "Magnus.F1!"),
        ("Sofia", "Gran", "Sofia.G1!")
    };

            foreach (var accountData in customerAccounts)
            {
                var customer = await context.Customers
                    .FirstOrDefaultAsync(c =>
                        c.FirstName == accountData.FirstName &&
                        c.LastName == accountData.LastName);

                if (customer == null)
                {
                    throw new InvalidOperationException(
                        $"Customer {accountData.FirstName} {accountData.LastName} was not found.");
                }

                // Retrieve the customer's email from ContactInfo.
                var contactInfo = await context.ContactInfos
                    .FirstOrDefaultAsync(c => c.CustomerId == customer.Id);

                if (contactInfo == null || string.IsNullOrWhiteSpace(contactInfo.Email))
                {
                    throw new InvalidOperationException(
                        $"Contact information or email was missing for {customer.FirstName} {customer.LastName}.");
                }

                var email = contactInfo.Email;

                // Check whether an Identity account already exists for this customer.
                var existingUser = await userManager.Users
                    .FirstOrDefaultAsync(u => u.CustomerId == customer.Id);

                if (existingUser == null)
                {
                    // Check whether the email is already used by another account.
                    existingUser = await userManager.FindByEmailAsync(email);

                    if (existingUser != null)
                    {
                        throw new InvalidOperationException(
                            $"Identity account {email} already exists but is not linked to the expected customer.");
                    }

                    var newUser = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true,
                        CustomerId = customer.Id,
                        EmployeeId = null
                    };

                    var createResult = await userManager.CreateAsync(
                        newUser,
                        accountData.Password);

                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            createResult.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Failed to create Identity account {email}: {errors}");
                    }

                    existingUser = newUser;
                }
                
                // Ensure that the customer account has the Customer role.
                if (!await userManager.IsInRoleAsync(existingUser, "Customer"))
                {
                    var roleResult = await userManager.AddToRoleAsync(
                        existingUser,
                        "Customer");

                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join(
                            ", ",
                            roleResult.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Failed to assign Customer role to {email}: {errors}");
                    }
                }
            }
        }

        private static async Task SeedBookingsAsync(ApplicationDbContext context)
        {
            var bookingData = new List<(
                string FirstName,
                string LastName,
                string Title)>
            {
                ("Anita", "Skog", "Customer Management System"),
                ("Göran", "Rost", "E-commerce Platform"),
                ("Lars", "Nyberg", "Company Website and Booking System")
            };

            foreach (var data in bookingData)
            {
                var customer = await context.Customers.FirstOrDefaultAsync(c =>
                    c.FirstName == data.FirstName &&
                    c.LastName == data.LastName);

                if (customer == null)
                {
                    throw new InvalidOperationException(
                        $"Customer {data.FirstName} {data.LastName} was not found.");
                }

                var exists = await context.Bookings.AnyAsync(b =>
                    b.CustomerId == customer.Id &&
                    b.Title == data.Title);

                if (exists)
                {
                    continue;
                }

                context.Bookings.Add(new Booking
                {
                    CustomerId = customer.Id,
                    Title = data.Title,
                    Status = BookingStatus.Received
                });
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedScheduledAssignmentsAsync(
            ApplicationDbContext context)
        {
            var bookingData = new List<(
                string FirstName,
                string LastName,
                string BookingTitle,
                int Weeks)>
            {
                ("Anita", "Skog", "Customer Management System", 1),
                ("Göran", "Rost", "E-commerce Platform", 2),
                ("Lars", "Nyberg", "Company Website and Booking System", 3)
            };

            var employees = await context.Employees
                .OrderBy(e => e.Id)
                .ToListAsync();

            if (employees.Count == 0)
            {
                throw new InvalidOperationException(
                    "No employees were found for scheduled assignments.");
            }

            // Start on the next Monday (or today if today is Monday).
            var currentDate = DateOnly.FromDateTime(DateTime.Today);

            int daysUntilMonday =
                ((int)DayOfWeek.Monday - (int)currentDate.DayOfWeek + 7) % 7;

            currentDate = currentDate.AddDays(daysUntilMonday);

            var shifts = new List<(TimeOnly Start, TimeOnly End)>
            {
                (new TimeOnly(8, 0), new TimeOnly(12, 0)),
                (new TimeOnly(13, 0), new TimeOnly(17, 0))
            };

            // Load existing assignments to avoid duplicates.
            var existingAssignments = await context.ScheduledAssignments
                .Select(a => new
                {
                    a.BookingId,
                    a.EmployeeId,
                    a.Date,
                    a.Start,
                    a.End
                })
                .ToListAsync();

            var existingKeys = existingAssignments
                .Select(a => (
                    a.BookingId,
                    a.EmployeeId,
                    a.Date,
                    a.Start,
                    a.End))
                .ToHashSet();

            foreach (var data in bookingData)
            {
                var customer = await context.Customers.FirstOrDefaultAsync(c =>
                    c.FirstName == data.FirstName &&
                    c.LastName == data.LastName);

                if (customer == null)
                {
                    throw new InvalidOperationException(
                        $"Customer {data.FirstName} {data.LastName} was not found.");
                }

                var booking = await context.Bookings.FirstOrDefaultAsync(b =>
                    b.CustomerId == customer.Id &&
                    b.Title == data.BookingTitle);

                if (booking == null)
                {
                    throw new InvalidOperationException(
                        $"Booking '{data.BookingTitle}' was not found.");
                }

                // Five weekdays per week, with two shifts per day.
                int workingDays = data.Weeks * 5;

                for (int day = 0; day < workingDays; day++)
                {
                    // Skip Saturday and Sunday.
                    while (currentDate.DayOfWeek == DayOfWeek.Saturday ||
                           currentDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        currentDate = currentDate.AddDays(1);
                    }

                    foreach (var shift in shifts)
                    {
                        // Assign every employee to each shift.
                        foreach (var employee in employees)
                        {
                            var key = (
                                booking.Id,
                                employee.Id,
                                currentDate,
                                shift.Start,
                                shift.End);

                            if (!existingKeys.Add(key))
                            {
                                continue;
                            }

                            context.ScheduledAssignments.Add(
                                new ScheduledAssignment
                                {
                                    BookingId = booking.Id,
                                    EmployeeId = employee.Id,
                                    Date = currentDate,
                                    Start = shift.Start,
                                    End = shift.End
                                });
                        }
                    }

                    currentDate = currentDate.AddDays(1);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}

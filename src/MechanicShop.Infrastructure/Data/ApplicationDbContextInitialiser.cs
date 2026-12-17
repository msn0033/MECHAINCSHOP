using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using MechanicShop.Domain.Employees;
using MechanicShop.Domain.Identity;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;
using MechanicShop.Domain.Workorders;
using MechanicShop.Domain.Workorders.Enums;
using MechanicShop.Infrastructure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;


namespace MechanicShop.Infrastructure.Data
{
    public class ApplicationDbContextInitialiser(
        ILogger<ApplicationDbContextInitialiser> logger,
        AppDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager

        )
    {

        private readonly ILogger<ApplicationDbContextInitialiser> _logger = logger;
        private readonly AppDbContext _context = context;
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;

        public async Task InitialiseAsync()
        {
            try
            {
                // إنشاء قاعدة البيانات والجداول تلقائياً إذا لم تكن موجودة مسبقاً
                await _context.Database.EnsureCreatedAsync();


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initialising the database.");
                throw;
            }
        }

        public async Task SeedAsync()
        {
            try
            {
                await TrySeedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database.");

                throw;
            }
        }

        private async Task TrySeedAsync()
        {
            // Default roles
            #region Default roles
            var managerRole = new IdentityRole(nameof(Role.Manager));
            if (_roleManager.Roles.All(r => r.Name != managerRole.Name))
            {
                await _roleManager.CreateAsync(managerRole);
            }
            var laborRole = new IdentityRole(nameof(Role.Labor));

            if (_roleManager.Roles.All(x => x.Name != laborRole.Name))
            {
                await _roleManager.CreateAsync(laborRole);
            }

            #endregion

            // Default users
            #region  Default users
            var manager = new AppUser
            {
                Id = "19a59129-6c20-417a-834d-11a208d32d96",
                Email = "pm@localhost",
                UserName = "pm@localhost",

                EmailConfirmed = true
            };

            if (_userManager.Users.All(u => u.Email != manager.Email))
            {
                await _userManager.CreateAsync(manager, manager.Email);

                if (!string.IsNullOrWhiteSpace(managerRole.Name))
                {
                    await _userManager.AddToRolesAsync(manager, [managerRole.Name]);
                }
            }

            var labor01 = new AppUser
            {
                Id = "b6327240-0aea-46fc-863a-777fc4e42560",
                Email = "john.labor@localhost",
                UserName = "john.labor@localhost",
                EmailConfirmed = true
            };

            if (_userManager.Users.All(u => u.Email != labor01.Email))
            {
                await _userManager.CreateAsync(labor01, labor01.Email);
                if (!string.IsNullOrWhiteSpace(laborRole.Name))
                {
                    await _userManager.AddToRolesAsync(labor01, [laborRole.Name]);
                }
            }

            var labor02 = new AppUser
            {
                Id = "8104ab20-26c2-4651-b1de-c0baf04dbbd9",
                Email = "peter.labor@localhost",
                UserName = "peter.labor@localhost",
                EmailConfirmed = true
            };

            if (!await _userManager.Users.AnyAsync(u => u.Email == labor02.Email))
            {
                await _userManager.CreateAsync(labor02, labor02.Email);
                if (!string.IsNullOrWhiteSpace(laborRole.Name))
                {
                    await _userManager.AddToRoleAsync(labor02, laborRole.Name);
                }

            }

            var labor03 = new AppUser
            {
                Id = "e17c83de-1089-4f19-bf79-5f789133d37f",
                Email = "kevin.labor@localhost",
                UserName = "kevin.labor@localhost",
                EmailConfirmed = true
            };
            if (!await _userManager.Users.AnyAsync(x => x.Email == labor03.Email))
            {
                await _userManager.CreateAsync(labor03, labor03.Email);
                if (!string.IsNullOrWhiteSpace(laborRole.Name))
                {
                    await _userManager.AddToRoleAsync(labor03, labor03.Email);

                }
            }
            var labor04 = new AppUser
            {
                Id = "54cd01ba-b9ae-4c14-bab6-f3df0219ba4c",
                Email = "suzan.labor@localhost",
                UserName = "suzan.labor@localhost",
                EmailConfirmed = true
            };

            if (!await _userManager.Users.AnyAsync(x => x.Email == labor04.Email))
            {
                await _userManager.CreateAsync(labor04, labor04.Email);
                if (!string.IsNullOrWhiteSpace(laborRole.Name))
                {
                    await _userManager.AddToRoleAsync(labor04, laborRole.Name);

                }
            }

            #endregion  Default users

            #region Employees

            if (!_context.Employees.Any())
            {

                _context.AddRange(
                    [
                        Employee.Create(Guid.Parse(manager.Id),"Primary", "Manager",Role.Manager).Value,
                        Employee.Create(Guid.Parse(labor01.Id), "John", "S.", Role.Labor).Value,
                        Employee.Create(Guid.Parse(labor02.Id), "Peter", "R.", Role.Labor).Value,
                        Employee.Create(Guid.Parse(labor03.Id), "Kevin", "M.", Role.Labor).Value,
                        Employee.Create(Guid.Parse(labor04.Id), "Suzan", "L.", Role.Labor).Value
                    ]
                    );
            }
            #endregion

            #region Customers
            if (!_context.Customers.Any())
            {
                List<Vehicle> vehicles = [
                    Vehicle.Create(Guid.Parse("550e8400-e29b-41d4-a716-446655440000"), make: "Toyota", model: "Camry", year:2020, licensePlate: "ABC123").Value,
                    Vehicle.Create(Guid.Parse("7b9f3c21-8a45-4d72-b6e1-91c5f8a23467"),make:"Honda",model:"Civic",year:2018,licensePlate:"XYZ456").Value

                ];

                _context.AddRange
                    (
                         [
                            Customer.Create(id: Guid.Parse("3f2504e0-4f89-41d3-9a0c-0305e82c3301"),name: "john",phoneNumber: "123456789",email:"john.doe@localhost",vehicles:vehicles).Value,
                            Customer.Create(id: Guid.Parse("6ba7b810-9dad-41d1-80b4-00c04fd430c8"),name: "Sarah Peter",phoneNumber: "987654321",email:"sarah.peter@localhost",
                            vehicles:[
                                       Vehicle.Create(id:Guid.Parse("f47ac10b-58cc-4372-a567-0e02b2c3d479"),make:"Ford",model:"Focus",year:2023,licensePlate:"DEF789").Value,
                                       Vehicle.Create(id:Guid.Parse("9c858901-8a57-4791-81fe-4c455b099bc9"),make:"Chevrolet",model:"Malibu",year:2021,licensePlate:"GHI012").Value,
                                     ]).Value

                         ]
                    );
            }
            #endregion

            #region RepairTasks
            if (!_context.RepairTasks.Any())
            {
                _context.RepairTasks.AddRange([
                RepairTask.Create(id: Guid.Parse("616aebb1-d515-4b40-8d47-8d5c0b67a313"), name: "Engine Oil Change", laborCost: 50.00m, estimatedDurationInMins: RepairDurationInMinutes.Min60, parts: [Part.Create(Guid.Parse("ec65225c-9066-4a1c-974f-f183c39fdd16"), "Engine Oil", 25.00m, 1).Value, Part.Create(Guid.Parse("62ad80e3-2cff-41af-ab40-16fab8db8b38"), "Oil Filter", 10.00m, 1).Value]).Value,
                RepairTask.Create(id: Guid.Parse("4fa0be55-06f6-4616-b086-e1f0c9354cd8"), name: "Brake Replacement", laborCost: 150.00m, estimatedDurationInMins: RepairDurationInMinutes.Min90, parts: [Part.Create(Guid.Parse("86375a12-715e-4aa4-aad9-c0f9ccf44a14"), "Brake Pads", 40.00m, 2).Value, Part.Create(Guid.Parse("526d89c3-a971-4ea7-ba15-de6b50b13c21"), "Brake Fluid", 15.00m, 1).Value]).Value,
                RepairTask.Create(id: Guid.Parse("a376b5d1-6b2d-4dd8-883e-d3d1721c1316"), name: "Tire Rotation", laborCost: 30.00m, estimatedDurationInMins: RepairDurationInMinutes.Min45, parts: [Part.Create(Guid.Parse("a46f974e-a198-4098-8a1f-6be6e68ec743"), "Tire Valve", 5.00m, 4).Value]).Value,
                RepairTask.Create(id: Guid.Parse("a770cc6e-0c8b-4ac5-9ee6-6928682bd47e"), name: "Battery Replacement", laborCost: 70.00m, estimatedDurationInMins: RepairDurationInMinutes.Min30, parts: [Part.Create(Guid.Parse("d4fd3255-29dc-4d45-9d87-f58ab98bc28b"), "Car Battery", 120.00m, 1).Value]).Value,
                RepairTask.Create(id: Guid.Parse("e4c2b675-4a60-488f-a7b4-61966e7e80e3"), name: "Wheel Alignment", laborCost: 80.00m, estimatedDurationInMins: RepairDurationInMinutes.Min60, parts: [Part.Create(Guid.Parse("fa3b9a7e-1c2d-4e3f-9b8a-0c1d2e3f4a5b"), "Alignment Shim Kit (per wheel)", 5.00m, 4).Value]).Value,
                RepairTask.Create(id: Guid.Parse("1cb1608c-3bc7-4325-99c3-8244c0fb412f"), name: "Air Conditioning Recharge", laborCost: 100.00m, estimatedDurationInMins: RepairDurationInMinutes.Min30, parts: [Part.Create(Guid.Parse("526dca0a-d236-47d3-8e8f-c83d555b2de9"), "Refrigerant", 50.00m, 1).Value]).Value,
                RepairTask.Create(id: Guid.Parse("a8e9b4e0-8581-40df-967d-51a0f4fabc0e"), name: "Spark Plug Replacement", laborCost: 90.00m, estimatedDurationInMins: RepairDurationInMinutes.Min60, parts: [Part.Create(Guid.Parse("019f5eab-a8a5-44d4-92b3-1f998e3f10c2"), "Spark Plug", 10.00m, 4).Value]).Value,
                RepairTask.Create(id: Guid.Parse("90f2f3ef-3357-439e-9689-628aa08200c1"), name: "Engine Diagnostic", laborCost: 120.00m, estimatedDurationInMins: RepairDurationInMinutes.Min120, parts: [Part.Create(Guid.Parse("c3d4e5f6-a7b8-9c0d-1e2f-3a4b5c6d7e8f"), "Smoke Leak Detector Fluid Cartridge", 20.00m, 1).Value]).Value,
                RepairTask.Create(id: Guid.Parse("d124651e-ca72-467e-ba28-81ea4a2080bc"), name: "Timing Belt Replacement", laborCost: 200.00m, estimatedDurationInMins: RepairDurationInMinutes.Min120, parts: [Part.Create(Guid.Parse("06b764a0-73a2-4c37-b279-adae3856499c"), "Timing Belt", 75.00m, 1).Value]).Value,
                RepairTask.Create(id: Guid.Parse("cee9b309-8620-4028-8d38-2532771ab3ea"), name: "Transmission Fluid Change", laborCost: 100.00m, estimatedDurationInMins: RepairDurationInMinutes.Min45, parts: [Part.Create(Guid.Parse("0a8b0c19-873a-4da0-811b-45ff85bca0ed"), "Transmission Fluid", 60.00m, 1).Value]).Value
                ]);
            }

            #endregion

            await _context.SaveChangesAsync();

            if (!await _context.WorkOrders.AnyAsync())
            {
                var repairTasks = await _context.RepairTasks.ToListAsync();
                var vehicles = await _context.Vehicles.ToListAsync();
                string[] labors = [labor01.Id, labor02.Id, labor03.Id, labor04.Id];
                Spot[] spots = [Spot.A, Spot.B, Spot.C, Spot.D];

                var generatedWorkOrders = new List<WorkOrder>();
                Random random = new Random();
                DateTimeOffset startDate = DateTimeOffset.Now.Date.AddDays(1); // Start from tomorrow
                DateTimeOffset endDate = startDate.AddMonths(1);// Generate for the next month
                TimeSpan openTime = TimeSpan.FromHours(12);
                TimeSpan closeTime = TimeSpan.FromHours(23);
                int totalMinutes =(int) (closeTime - openTime).TotalMinutes;


            }

        }

    }

    public static class InitialiserExtensions
    {
        // Initialize the database and seed initial application data
        public static async Task InitialiseDatabaseAsync ( this WebApplication app)
        {
            // إنشاء نطاق مستقل لإدارة الخدمات ذات دورة الحياة Scoped
            using var scop = app.Services.CreateScope();
            // الحصول على خدمة تهيئة قاعدة البيانات من Dependency Injection
            var initialiser = scop.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();
            // إنشاء قاعدة البيانات وتطبيق عمليات الترحيل (Migrations)
            await initialiser.InitialiseAsync();
            // إضافة البيانات الأولية إلى قاعدة البيانات (Seed Data)
            await initialiser.SeedAsync();

        }
    }

}


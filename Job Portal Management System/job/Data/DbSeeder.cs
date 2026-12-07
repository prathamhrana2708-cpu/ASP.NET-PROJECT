using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using JobPortal.Models;

namespace JobPortal.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Seed Roles: Admin and JobSeeker
            string[] roles = { "Admin", "JobSeeker" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Default Admin Account
            var adminEmail = "admin@jobportal.com";
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true
                };

                var createAdminResult = await userManager.CreateAsync(adminUser, "Admin@123");
                if (createAdminResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Seed Sample Jobs if none exist
            if (!await context.Jobs.AnyAsync())
            {
                var sampleJobs = new List<Job>
                {
                    new Job
                    {
                        Title = "Full Stack .NET Developer",
                        CompanyName = "TechSphere Solutions",
                        Location = "Bengaluru, Karnataka",
                        Description = "We are seeking a talented Full Stack .NET Developer to build scalable enterprise web applications. You will collaborate with cross-functional teams to design, develop, and maintain cloud-native systems using ASP.NET Core, C#, EF Core, and modern front-end frameworks.",
                        RequiredSkills = "C#, ASP.NET Core 8, Entity Framework Core, SQL Server, Bootstrap 5, RESTful APIs, Git",
                        PostedDate = DateTime.Today.AddDays(-5),
                        LastDateToApply = DateTime.Today.AddDays(25),
                        IsActive = true
                    },
                    new Job
                    {
                        Title = "Junior Web Developer (.NET & JavaScript)",
                        CompanyName = "NexGen Infotech",
                        Location = "Hyderabad, Telangana",
                        Description = "Exciting opportunity for freshers and junior developers! Join our fast-growing software team to develop responsive web applications, fix bugs, write unit tests, and learn enterprise software development best practices.",
                        RequiredSkills = "C#, HTML5, CSS3, JavaScript, ASP.NET Core MVC, SQL Server basics",
                        PostedDate = DateTime.Today.AddDays(-3),
                        LastDateToApply = DateTime.Today.AddDays(20),
                        IsActive = true
                    },
                    new Job
                    {
                        Title = "Senior Database Administrator (SQL Server)",
                        CompanyName = "DataMatrix Analytics",
                        Location = "Pune, Maharashtra",
                        Description = "Responsible for performance tuning, high availability, backup & recovery strategies, and database optimization for high-throughput enterprise SQL Server databases.",
                        RequiredSkills = "MS SQL Server, T-SQL, Index Tuning, Query Optimization, SSIS, Database Security",
                        PostedDate = DateTime.Today.AddDays(-7),
                        LastDateToApply = DateTime.Today.AddDays(15),
                        IsActive = true
                    },
                    new Job
                    {
                        Title = "Cloud & DevOps Engineer",
                        CompanyName = "CloudNova Systems",
                        Location = "Remote / Noida",
                        Description = "Help us automate deployment pipelines and manage cloud infrastructure on Microsoft Azure. You will implement CI/CD workflows, Docker containers, and ensure system reliability and uptime.",
                        RequiredSkills = "Azure DevOps, CI/CD, Docker, Kubernetes, PowerShell, Terraform, C# basics",
                        PostedDate = DateTime.Today.AddDays(-2),
                        LastDateToApply = DateTime.Today.AddDays(30),
                        IsActive = true
                    },
                    new Job
                    {
                        Title = "QA Automation Engineer",
                        CompanyName = "Apex Quality Labs",
                        Location = "Chennai, Tamil Nadu",
                        Description = "Looking for an Automation Test Engineer to create robust test automation suites for web applications. You will write automated end-to-end tests, perform API testing, and integrate tests with CI pipelines.",
                        RequiredSkills = "Selenium WebDriver, C#, NUnit, Postman, REST API Testing, JIRA",
                        PostedDate = DateTime.Today.AddDays(-4),
                        LastDateToApply = DateTime.Today.AddDays(18),
                        IsActive = true
                    },
                    new Job
                    {
                        Title = "UI/UX & Frontend Developer",
                        CompanyName = "CreativeByte Studios",
                        Location = "Mumbai, Maharashtra",
                        Description = "Passionate frontend developer needed to craft beautiful, responsive, and accessible user interfaces. You will work closely with product designers to implement clean designs with Bootstrap 5 and JavaScript.",
                        RequiredSkills = "HTML5, CSS3, JavaScript ES6+, Bootstrap 5, Responsive Design, Figma basics",
                        PostedDate = DateTime.Today.AddDays(-1),
                        LastDateToApply = DateTime.Today.AddDays(35),
                        IsActive = true
                    },
                    new Job
                    {
                        Title = "Mobile Application Developer (.NET MAUI)",
                        CompanyName = "Mobility Horizons",
                        Location = "Gurugram, Haryana",
                        Description = "Build cross-platform mobile apps for Android and iOS using .NET MAUI and C#. Integrate RESTful backend APIs and ensure smooth mobile app performance and responsive layouts.",
                        RequiredSkills = ".NET MAUI, C#, XAML, Mobile UI/UX, REST APIs, SQLite",
                        PostedDate = DateTime.Today.AddDays(-6),
                        LastDateToApply = DateTime.Today.AddDays(22),
                        IsActive = true
                    }
                };

                await context.Jobs.AddRangeAsync(sampleJobs);
                await context.SaveChangesAsync();
            }
        }
    }
}


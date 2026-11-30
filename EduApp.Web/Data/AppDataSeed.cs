using EduApp.Web.Models;
using EduApp.Web.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduApp.Web.Data;

public static class AppDataSeed
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        ApplicationDbContext context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        UserManager<ApplicationUser> userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        ApplicationUser instructor = await EnsureUserAsync(
            userManager,
            email: "egitmen@teknomosfer.com",
            password: "Egitmen1453",
            firstName: "Muhammed Furkan",
            lastName: "Buran",
            role: ApplicationRoles.Instructor);

        await EnsureUserAsync(
            userManager,
            email: "ogrenci@teknomosfer.com",
            password: "Ogrenci1453",
            firstName: "Burak",
            lastName: "Tuğra",
            role: ApplicationRoles.Student);

        if (await context.Courses.AnyAsync()) return;

        Category? category = await context.Categories
            .FirstOrDefaultAsync(c => c.Name == "Programlama");

        if (category is null)
        {
            category = new Category { Name = "Programlama" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();
        }

        Course course = new Course
        {
            Title = "C# ve Nesne Yönelimli Programlama",
            Description = "C# programlama dilinin temellerini ve nesne yönelimli programlama prensiplerini uygulamalı örneklerle öğrenin.",
            Level = CourseLevel.Beginner,
            CategoryId = category.Id,
            InstructorId = instructor.Id,
            CreatedAt = DateTime.UtcNow,
            Requirements = new List<CourseRequirement>
            {
                new CourseRequirement { Order = 1, Text = "Temel bilgisayar kullanımı bilgisi" },
                new CourseRequirement { Order = 2, Text = ".NET SDK ve Visual Studio veya VS Code kurulumu" }
            },
            Sections = new List<CourseSection>
            {
                new CourseSection
                {
                    Order = 1,
                    Title = "C# Temelleri",
                    Lessons = new List<Lesson>
                    {
                        new Lesson
                        {
                            Order = 1,
                            Title = "Değişkenler ve Veri Tipleri",
                            Content = "<p>C# güçlü tipli bir dildir. Değer tipleri (int, double, bool) ve referans tipleri (string, sınıflar) temel yapı taşlarıdır.</p>"
                        },
                        new Lesson
                        {
                            Order = 2,
                            Title = "Koşul Yapıları ve Döngüler",
                            Content = "<p>Program akışını yönlendirmek için if-else, switch, for ve foreach yapıları kullanılır.</p>"
                        }
                    }
                },
                new CourseSection
                {
                    Order = 2,
                    Title = "Nesne Yönelimli Programlama",
                    Lessons = new List<Lesson>
                    {
                        new Lesson
                        {
                            Order = 1,
                            Title = "Sınıflar ve Kapsülleme",
                            Content = "<p>Sınıflar, verileri ve davranışları bir arada tutan şablonlardır. Kapsülleme ile alanlara kontrollü erişim sağlanır.</p>"
                        }
                    }
                }
            }
        };

        context.Courses.Add(course);
        await context.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string firstName,
        string lastName,
        string role)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            IdentityResult createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                string errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                throw new Exception($"{email} kullanıcısı oluşturulamadı: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            IdentityResult roleResult = await userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                string errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new Exception($"{email} kullanıcısına {role} rolü atanamadı: {errors}");
            }
        }

        return user;
    }
}
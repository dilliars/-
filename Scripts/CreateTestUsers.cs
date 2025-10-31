// =============================================
// Скрипт для создания тестовых пользователей
// через ASP.NET Identity
// 
// ВАЖНО: Этот код нужно добавить в Program.cs
// или запустить через отдельный консольный скрипт
// =============================================

using Microsoft.AspNetCore.Identity;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Scripts;

public class TestUsersCreator
{
    public static async Task CreateTestUsersAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Создание ролей если их нет
        string[] roles = { "Администратор", "Тренер", "Ученик" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Создание администратора
        var admin = new ApplicationUser
        {
            UserName = "admin@dancestudio.meow",
            Email = "admin@dancestudio.meow",
            EmailConfirmed = true,
            FirstName = "Администратор",
            LastName = "Системы",
            Role = "Администратор",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        if (await userManager.FindByEmailAsync(admin.Email) == null)
        {
            var result = await userManager.CreateAsync(admin, "Admin1234!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Администратор");
                Console.WriteLine("Администратор создан: admin@dancestudio.meow / Admin1234!");
            }
        }

        // Создание тренеров
        var instructors = new[]
        {
            new { Email = "instructor1@dancestudio.meow", FirstName = "Мария", LastName = "Иванова", Password = "Instructor1234!" },
            new { Email = "instructor2@dancestudio.meow", FirstName = "Анна", LastName = "Петрова", Password = "Instructor1234!" },
            new { Email = "instructor3@dancestudio.meow", FirstName = "Елена", LastName = "Сидорова", Password = "Instructor1234!" }
        };

        foreach (var instructorData in instructors)
        {
            var instructor = new ApplicationUser
            {
                UserName = instructorData.Email,
                Email = instructorData.Email,
                EmailConfirmed = true,
                FirstName = instructorData.FirstName,
                LastName = instructorData.LastName,
                Role = "Тренер",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            if (await userManager.FindByEmailAsync(instructor.Email) == null)
            {
                var result = await userManager.CreateAsync(instructor, instructorData.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(instructor, "Тренер");
                    Console.WriteLine($"Тренер создан: {instructor.Email} / {instructorData.Password}");
                }
            }
        }

        // Создание учеников
        var students = new[]
        {
            new { Email = "student1@test.com", FirstName = "Иван", LastName = "Петров", Password = "Student1234!" },
            new { Email = "student2@test.com", FirstName = "Мария", LastName = "Иванова", Password = "Student1234!" },
            new { Email = "student3@test.com", FirstName = "Ольга", LastName = "Смирнова", Password = "Student1234!" },
            new { Email = "testuser@example.com", FirstName = "Тест", LastName = "Пользователь", Password = "Test1234!" }
        };

        foreach (var studentData in students)
        {
            var student = new ApplicationUser
            {
                UserName = studentData.Email,
                Email = studentData.Email,
                EmailConfirmed = true,
                FirstName = studentData.FirstName,
                LastName = studentData.LastName,
                Role = "Ученик",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            if (await userManager.FindByEmailAsync(student.Email) == null)
            {
                var result = await userManager.CreateAsync(student, studentData.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(student, "Ученик");
                    Console.WriteLine($"Ученик создан: {student.Email} / {studentData.Password}");
                }
            }
        }

        Console.WriteLine("Все тестовые пользователи созданы успешно!");
    }
}







using CommunityJobs.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityJobs.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            // Seed South African provinces
            if (!await context.Provinces.AnyAsync())
            {
                var provinces = new List<Province>
                {
                    new Province { ProvinceName = "Eastern Cape" },
                    new Province { ProvinceName = "Free State" },
                    new Province { ProvinceName = "Gauteng" },
                    new Province { ProvinceName = "KwaZulu-Natal" },
                    new Province { ProvinceName = "Limpopo" },
                    new Province { ProvinceName = "Mpumalanga" },
                    new Province { ProvinceName = "Northern Cape" },
                    new Province { ProvinceName = "North West" },
                    new Province { ProvinceName = "Western Cape" }
                };

                await context.Provinces.AddRangeAsync(provinces);
            }

            // Seed job categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { CategoryName = "Cleaning" },
                    new Category { CategoryName = "Gardening" },
                    new Category { CategoryName = "Construction" },
                    new Category { CategoryName = "Plumbing" },
                    new Category { CategoryName = "Electrical" },
                    new Category { CategoryName = "Painting" },
                    new Category { CategoryName = "Farming" },
                    new Category { CategoryName = "Domestic Work" },
                    new Category { CategoryName = "Babysitting" },
                    new Category { CategoryName = "General Labour" },
                    new Category { CategoryName = "Moving and Transport" },
                    new Category { CategoryName = "Other" }
                };

                await context.Categories.AddRangeAsync(categories);
            }

            await context.SaveChangesAsync();
        }
    }
}
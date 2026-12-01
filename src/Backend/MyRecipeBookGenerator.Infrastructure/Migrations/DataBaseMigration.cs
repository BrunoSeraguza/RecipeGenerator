using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyRecipeBookGenerator.Infrastructure.DataAccess;

namespace MyRecipeBookGenerator.Infrastructure.Migrations;

public class DataBaseMigration
{
    public static async Task ExecuteMigrate(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<MyRecipeBookDbContext>();

        await dbContext.Database.MigrateAsync();    
    }
}

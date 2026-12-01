using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Options;
using MyRecipeBookGenerator.Api.Converter;
using MyRecipeBookGenerator.Api.Filters;
using MyRecipeBookGenerator.Application;
using MyRecipeBookGenerator.Infrastructure;
using MyRecipeBookGenerator.Infrastructure.Migrations;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(
    options => options.JsonSerializerOptions.Converters.Add(new StringConverter())
    );
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
//MyRecipeBookGenerator.Application.DependencyInjectionExtension.AddApplication(builder.Services);
//MyRecipeBookGenerator.Infrastructure.DependencyInjectionExtension.AddInfrastructure(builder.Services);
builder.Services.Configure<RequestLocalizationOptions>(options =>
{

    var suportedLanguages = new List<CultureInfo> { new("en"), new("es"),new("pt-BR")};

    options.DefaultRequestCulture = new  RequestCulture("en");
    options.SupportedCultures = suportedLanguages;
    options.SupportedUICultures = suportedLanguages;

    options.RequestCultureProviders = new List<IRequestCultureProvider> { new AcceptLanguageHeaderRequestCultureProvider() };

});
builder.Services.AddMvc(options => options.Filters.Add<ExceptionFilter>());
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

var optionsLocatization = app.Services.GetRequiredService<IOptions< RequestLocalizationOptions>>();
app.UseRequestLocalization(optionsLocatization.Value);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await ExecuteMigration();

app.Run();


async Task ExecuteMigration()
{
    await using var scope = app.Services.CreateAsyncScope();
    await DataBaseMigration.ExecuteMigrate(scope.ServiceProvider);
}
using RecipeBook.Application;
using RecipeBook.Infrastructure;
using RecipeBook.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IRecipeService, RecipeService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(async context => {
    var response = context.HttpContext.Response;

    if (response.StatusCode == StatusCodes.Status404NotFound) {
        var problem = new Microsoft.AspNetCore.Mvc.ProblemDetails {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad Request",
            Detail = "The requested API endpoint does not exist."
        };

        response.ContentType = "application/problem+json";
        await response.WriteAsJsonAsync(problem);
    }
});

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
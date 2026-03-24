using System.Text.Json;
using RecipeBook.Domain;
using RecipeBook.Application;
using Microsoft.Extensions.Hosting;

namespace RecipeBook.Infrastructure;

public class RecipeRepository : IRecipeRepository {
private readonly string _filePath;
public RecipeRepository(IHostEnvironment env)
    {
        // The repository figures out its own path using the injected environment
        _filePath = Path.Combine(env.ContentRootPath, "Data", "data.json");
    }

    public async Task<IEnumerable<Recipe>> GetAllAsync() {
        if (!File.Exists(_filePath)) return Enumerable.Empty<Recipe>();
        var json = await File.ReadAllTextAsync(_filePath);
        var root = JsonSerializer.Deserialize<RecipeRoot>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return root?.Recipes ?? Enumerable.Empty<Recipe>();
    }

    public async Task<bool> SaveAllAsync(IEnumerable<Recipe> recipes) {
        var json = JsonSerializer.Serialize(new { recipes }, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
        return true;
    }
}

public class RecipeRoot { public List<Recipe> Recipes { get; set; } = new(); }
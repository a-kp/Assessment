using RecipeBook.Domain;

namespace RecipeBook.Application;
public class RecipeService : IRecipeService {
    private readonly IRecipeRepository _repository;

    public RecipeService(IRecipeRepository repository) {
        _repository = repository;
    }

    public async Task<IEnumerable<string>> GetRecipeNamesAsync() {
        var recipes = await _repository.GetAllAsync();
        return recipes.Select(r => r.Name);
    }

    public async Task<RecipeDetailsDto?> GetRecipeDetailsAsync(string name) {
        var recipe = (await _repository.GetAllAsync())
            .FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (recipe == null) return null;

        return new RecipeDetailsDto(
            recipe.Ingredients,
            recipe.Instructions.Count
        );
    }
    public async Task<RecipeMoreDetailsDto?> GetRecipeMoreDetailsAsync(string name)
    {
            var recipe = (await _repository.GetAllAsync())
            .FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (recipe == null) return null;

        return new RecipeMoreDetailsDto(
            recipe.Ingredients,
            recipe.Instructions
        );
    }

    public async Task<bool> AddRecipeAsync(RecipeDto dto) {
        var recipes = (await _repository.GetAllAsync()).ToList();
        if (recipes.Any(r => r.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase))) return false;

        recipes.Add(new Recipe { Name = dto.Name, Ingredients = dto.Ingredients, Instructions = dto.Instructions });
        return await _repository.SaveAllAsync(recipes);
    }

    public async Task<bool> UpdateRecipeAsync(string name, RecipeDto dto) {
        var recipes = (await _repository.GetAllAsync()).ToList();
        var index = recipes.FindIndex(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (index == -1) return false;

        recipes[index] = new Recipe { Name = dto.Name, Ingredients = dto.Ingredients, Instructions = dto.Instructions };
        return await _repository.SaveAllAsync(recipes);
    }

    public async Task<bool> DeleteRecipeAsync(string name) {
        var recipes = (await _repository.GetAllAsync()).ToList();
        var recipe = recipes.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (recipe == null) return false;

        recipes.Remove(recipe);
        return await _repository.SaveAllAsync(recipes);
    }
}
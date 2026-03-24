using System.ComponentModel.DataAnnotations;
using RecipeBook.Domain;

namespace RecipeBook.Application;

public record RecipeDto(
    [Required]
    [RegularExpression(@"^.*\S.*$", ErrorMessage = "Validation error: Name cannot be empty")]
    string Name,

    [Required]
    [NotNullOrEmptyItems(ErrorMessage = "Validation error:At least one non-empty ingredient is required.")]
    List<string> Ingredients,

    [Required]
    [NotNullOrEmptyItems(ErrorMessage = "Validation error: At least one non-empty instruction step is required.")]
    List<string> Instructions
);
public record RecipeDetailsDto(List<string> Ingredients, int NumberOfSteps);
public record RecipeMoreDetailsDto(List<string> Ingredients, List<string> Instructions);

public interface IRecipeRepository {
    Task<IEnumerable<Recipe>> GetAllAsync();
    Task<bool> SaveAllAsync(IEnumerable<Recipe> recipes);
}

public interface IRecipeService {
    Task<IEnumerable<string>> GetRecipeNamesAsync();
    Task<RecipeDetailsDto?> GetRecipeDetailsAsync(string name);
    Task<RecipeMoreDetailsDto?> GetRecipeMoreDetailsAsync(string name);
    Task<bool> AddRecipeAsync(RecipeDto dto);
    Task<bool> UpdateRecipeAsync(string name, RecipeDto dto);
    Task<bool> DeleteRecipeAsync(string name);
}
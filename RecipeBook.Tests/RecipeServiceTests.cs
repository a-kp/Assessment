using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RecipeBook.Application;
using RecipeBook.Domain;
using Xunit;

namespace RecipeBook.Tests;

public class RecipeServiceTests
{
    private class InMemoryRecipeRepository : IRecipeRepository
    {
        private readonly List<Recipe> _recipes;

        public InMemoryRecipeRepository(IEnumerable<Recipe> recipes)
        {
            _recipes = recipes.ToList();
        }

        public Task<IEnumerable<Recipe>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Recipe>>(_recipes);
        }

        public Task<bool> SaveAllAsync(IEnumerable<Recipe> recipes)
        {
            _recipes.Clear();
            _recipes.AddRange(recipes);
            return Task.FromResult(true);
        }
    }

    private static RecipeService CreateServiceWithRecipes(IEnumerable<Recipe> recipes)
    {
        var repo = new InMemoryRecipeRepository(recipes);
        return new RecipeService(repo);
    }

    [Fact]
    public async Task GetRecipeNamesAsync_Returns_All_Names()
    {
        var service = CreateServiceWithRecipes(new[]
        {
            new Recipe { Name = "scrambledEggs" },
            new Recipe { Name = "garlicPasta" }
        });

        var names = await service.GetRecipeNamesAsync();

        Assert.Equal(new[] { "scrambledEggs", "garlicPasta" }, names);
    }

    [Fact]
    public async Task GetRecipeDetailsAsync_Returns_Ingredients_And_NumberOfSteps_When_Found()
    {
        var recipe = new Recipe
        {
            Name = "garlicPasta",
            Ingredients = new List<string> { "500mL water", "100g spaghetti" },
            Instructions = new List<string> { "step1", "step2", "step3" }
        };
        var service = CreateServiceWithRecipes(new[] { recipe });

        var details = await service.GetRecipeDetailsAsync("garlicPasta");

        Assert.NotNull(details);
        Assert.Equal(recipe.Ingredients, details!.Ingredients);
        Assert.Equal(recipe.Instructions.Count, details.NumberOfSteps);
    }

    [Fact]
    public async Task GetRecipeDetailsAsync_Returns_Null_When_Not_Found()
    {
        var service = CreateServiceWithRecipes(new Recipe[0]);

        var details = await service.GetRecipeDetailsAsync("unknown");

        Assert.Null(details);
    }

    [Fact]
    public async Task AddRecipeAsync_Adds_New_Recipe_When_Name_Not_Duplicate()
    {
        var existing = new Recipe { Name = "scrambledEggs" };
        var service = CreateServiceWithRecipes(new[] { existing });

        var dto = new RecipeDto(
            "garlicPasta",
            new List<string> { "500mL water" },
            new List<string> { "step1" }
        );

        var result = await service.AddRecipeAsync(dto);

        Assert.True(result);
    }

    [Fact]
    public async Task AddRecipeAsync_Returns_False_When_Duplicate_Name()
    {
        var existing = new Recipe { Name = "garlicPasta" };
        var service = CreateServiceWithRecipes(new[] { existing });

        var dto = new RecipeDto(
            "garlicPasta",
            new List<string> { "500mL water" },
            new List<string> { "step1" }
        );

        var result = await service.AddRecipeAsync(dto);

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateRecipeAsync_Updates_When_Existing()
    {
        var existing = new Recipe
        {
            Name = "butteredBagel",
            Ingredients = new List<string> { "1 bagel", "butter" },
            Instructions = new List<string> { "cut", "spread" }
        };
        var service = CreateServiceWithRecipes(new[] { existing });

        var dto = new RecipeDto(
            "butteredBagel",
            new List<string> { "1 bagel", "2 tbsp butter" },
            new List<string> { "cut", "spread" }
        );

        var result = await service.UpdateRecipeAsync("butteredBagel", dto);

        Assert.True(result);
    }

    [Fact]
    public async Task UpdateRecipeAsync_Returns_False_When_Not_Found()
    {
        var service = CreateServiceWithRecipes(new Recipe[0]);

        var dto = new RecipeDto(
            "butteredBagel",
            new List<string> { "1 bagel", "2 tbsp butter" },
            new List<string> { "cut", "spread" }
        );

        var result = await service.UpdateRecipeAsync("butteredBagel", dto);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteRecipeAsync_Deletes_When_Existing()
    {
        var existing = new Recipe { Name = "chai" };
        var service = CreateServiceWithRecipes(new[] { existing });

        var result = await service.DeleteRecipeAsync("chai");

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteRecipeAsync_Returns_False_When_Not_Found()
    {
        var service = CreateServiceWithRecipes(new Recipe[0]);

        var result = await service.DeleteRecipeAsync("chai");

        Assert.False(result);
    }
}

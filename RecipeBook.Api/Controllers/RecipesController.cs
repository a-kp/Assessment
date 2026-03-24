using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RecipeBook.Application;

namespace RecipeBook.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase {
    private readonly IRecipeService _service;
    private readonly ILogger<RecipesController> _logger;

    public RecipesController(IRecipeService service, ILogger<RecipesController> logger) {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetNames() {
        var names = await _service.GetRecipeNamesAsync();
        _logger.LogInformation("GET Api returned {Count} recipe names", names.Count());
        return Ok(names);
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> GetDetails(string name) {
        var details = await _service.GetRecipeDetailsAsync(name);
        if (details == null) {
            _logger.LogInformation("GET Api- recipe not found");
            return NotFound("Recipe not found");
        }

        _logger.LogInformation("GET Api {Name} - returned recipe with {NumSteps} steps", name, details.NumberOfSteps);
        return Ok(details);
    }

    [HttpPost]
    public async Task<IActionResult> Create(RecipeDto recipe) {
        var success = await _service.AddRecipeAsync(recipe);

        if (!success) {
            _logger.LogInformation("POST Api - duplicate recipe name {Name}", recipe.Name);
            return BadRequest("Duplicate recipe name");
        }

        _logger.LogInformation("POST Api - created recipe {Name}", recipe.Name);
        return CreatedAtAction(nameof(GetDetails), new { name = recipe.Name }, recipe);
    }

    [HttpPut("{name}")]
    public async Task<IActionResult> Update(string name, RecipeDto recipe) {
        var success = await _service.UpdateRecipeAsync(name, recipe);

        if (!success) {
            _logger.LogInformation("PUT Api {Name} - recipe not found", name);
            return NotFound();
        }

        _logger.LogInformation("PUT Api {Name} - updated recipe", name);
        return NoContent();
    }

    [HttpDelete("{name}")]
    public async Task<IActionResult> Delete(string name) {
        var success = await _service.DeleteRecipeAsync(name);

        if (!success) {
            _logger.LogInformation("DELETE Api {Name} - recipe not found", name);
            return NotFound();
        }

        _logger.LogInformation("DELETE Api {Name} - deleted recipe", name);
        return NoContent();
    }

    [HttpGet("details/{name}")]
    public async Task<IActionResult> GetMoreDetails(string name) {
        var details = await _service.GetRecipeMoreDetailsAsync(name);
        if (details == null) {
            _logger.LogInformation("GET Api- recipe not found");
            return NotFound("Recipe not found");
        }

        _logger.LogInformation("GET Api {Name} - returned recipe with {NumIngredients} ingredients and {NumSteps} steps", name, details.Ingredients.Count, details.Instructions.Count);
        return Ok(details);
    }
}
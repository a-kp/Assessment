namespace RecipeBook.Domain;

public class Recipe {
    public string Name { get; set; } = string.Empty;
    public List<string> Ingredients { get; set; } = [];
    public List<string> Instructions { get; set; } = [];
}

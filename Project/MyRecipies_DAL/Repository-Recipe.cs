using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace MyRecipies_DAL
{
    public partial class Repository : IRecipe<Recipe>
    {
        public RepositoryResult<List<Recipe>> GetAllRecipes()
        {
            try
            {
                var recipes = context.Recipes.Include(r => r.Tags).ToList();  // Получаем все рецепты
                return new RepositoryResult<List<Recipe>> { Data = recipes, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Recipe>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the recipes." };
            }
        }

        public RepositoryResult<Recipe?> GetRecipeById(int id)
        {
            try
            {
                var recipe = context.Recipes.FirstOrDefault(x => x.Id == id);  // Получаем рецепт по ID
                if (recipe == null)
                    return new RepositoryResult<Recipe?> { Error = RepositoryError.NotFound, Message = $"Recipe with id = {id} not found." };

                return new RepositoryResult<Recipe?> { Data = recipe, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<Recipe?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the recipe." };
            }
        }

        public RepositoryResult<int?> GetRecipeIdByName(string name)
        {
            try
            {
                var recipe = context.Recipes.FirstOrDefault(x => x.Name == name);  // Получаем рецепт по имени
                if (recipe == null)
                    return new RepositoryResult<int?> { Error = RepositoryError.NotFound, Message = $"The recipe with the name {name} was not found." };

                return new RepositoryResult<int?> { Data = recipe.Id, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<int?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the recipe ID." };
            }
        }

        public RepositoryResult<bool> DelRecipe(int id)
        {
            try
            {
                var recipeResult = GetRecipeById(id);
                if (!recipeResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = recipeResult.Error, Message = recipeResult.Message };

                context.Recipes.Remove(recipeResult.Data);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't delete the recipe." };
            }
        }

        public RepositoryResult<bool> AddRecipe(Recipe recipe)
        {
            try
            {
                context.Recipes.Add(recipe);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Not a single change was saved." };
            }
        }

        public RepositoryResult<bool> UpdRecipe(int id, Recipe recipe)
        {
            try
            {
                var recipeResult = GetRecipeById(id);
                if (!recipeResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = recipeResult.Error, Message = recipeResult.Message };

                var existingRecipe = recipeResult.Data;
                existingRecipe.Update(recipe);

                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Error = RepositoryError.DatabaseUnavailable, Message = "The recipe could not be updated." };
            }
        }

        public RepositoryResult<List<(string, string)>> GetAllRecipeIngredientsById(int id)
        {
            try
            {
                var recipeResult = GetRecipeById(id);
                if (!recipeResult.IsSuccess || recipeResult.Data == null)
                {
                    return new RepositoryResult<List<(string, string)>>
                    {
                        Error = recipeResult.Error,
                        Message = recipeResult.Message ?? $"Recipe with ID = {id} not found.",
                        Data = new List<(string, string)>()
                    };
                }

                var ingredientsStr = recipeResult.Data.IngredientsStr;
                var ingredients = new List<(string, string)>();

                if (!string.IsNullOrWhiteSpace(ingredientsStr))
                {
                    // Регулярка ищет шаблон ( название - количество )
                    var pattern = @"\(\s*(.+?)\s*-\s*(.+?)\s*\)";
                    var matches = Regex.Matches(ingredientsStr, pattern);

                    foreach (Match match in matches)
                    {
                        if (match.Groups.Count == 3)
                        {
                            var name = match.Groups[1].Value.Trim();
                            var quantity = match.Groups[2].Value.Trim();
                            ingredients.Add((name, quantity));
                        }
                    }
                }

                return new RepositoryResult<List<(string, string)>>
                {
                    Data = ingredients,
                    Error = RepositoryError.None
                };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<(string, string)>>
                {
                    Error = RepositoryError.DatabaseUnavailable,
                    Message = "Couldn't extract ingredients."
                };
            }
        }
    }
}


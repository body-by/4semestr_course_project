using Microsoft.EntityFrameworkCore;

namespace MyRecipies_DAL
{
    public partial class Repository : IMix<Recipe, Step, User, Comment, Tag>
    {
        // Получить рецепт по ID шага
        public RepositoryResult<Recipe?> GetRecipeByStepId(int stepId)
        {
            try
            {
                var step = context.Steps.FirstOrDefault(x => x.Id == stepId);  // Ищем шаг по его ID
                if (step == null)
                    return new RepositoryResult<Recipe?> { Error = RepositoryError.NotFound, Message = "Step not found." };

                var recipe = context.Recipes.FirstOrDefault(x => x.Id == step.RecipeId);  // Ищем рецепт, связанный с этим шагом
                return new RepositoryResult<Recipe?> { Data = recipe, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<Recipe?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the recipe by step ID." };
            }
        }

        // Получить рецепт по ID комментария
        public RepositoryResult<Recipe?> GetRecipeByCommentId(int commentId)
        {
            try
            {
                var comment = context.Comments.FirstOrDefault(x => x.Id == commentId);  // Ищем комментарий по ID
                if (comment == null)
                    return new RepositoryResult<Recipe?> { Error = RepositoryError.NotFound, Message = "The comment was not found." };

                var recipe = context.Recipes.FirstOrDefault(x => x.Id == comment.RecipeId);  // Ищем рецепт, связанный с этим комментарием
                return new RepositoryResult<Recipe?> { Data = recipe, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<Recipe?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the recipe using the comment ID." };
            }
        }

        // Получить рецепты пользователя по ID
        public RepositoryResult<List<Recipe>> GetRecipesByUserId(int userId)
        {
            try
            {
                var recipes = context.Recipes.Where(x => x.UserId == userId).ToList();  // Получаем рецепты по ID пользователя
                return new RepositoryResult<List<Recipe>> { Data = recipes, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Recipe>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the user's recipes." };
            }
        }

        // Получить рецепты по ID тега
        public RepositoryResult<List<Recipe>> GetRecipesByTagId(int tagId)
        {
            try
            {
                var tag = context.Tags.FirstOrDefault(x => x.Id == tagId);  // Ищем тег по ID
                if (tag == null)
                    return new RepositoryResult<List<Recipe>> { Error = RepositoryError.NotFound, Message = "The tag was not found." };

                var recipes = context.Recipes.Where(x => x.Tags.Any(t => t.Id == tagId)).ToList();  // Ищем рецепты, связанные с этим тегом
                return new RepositoryResult<List<Recipe>> { Data = recipes, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Recipe>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get recipes by tag." };
            }
        }

        // Получить шаги по ID рецепта
        public RepositoryResult<List<Step>> GetStepsByRecipeId(int recipeId)
        {
            try
            {
                var steps = context.Steps.Where(x => x.RecipeId == recipeId).ToList();  // Получаем шаги, связанные с рецептом
                return new RepositoryResult<List<Step>> { Data = steps, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Step>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the steps for the recipe." };
            }
        }

        // Получить пользователя по ID рецепта
        public RepositoryResult<User?> GetUserByRecipeId(int recipeId)
        {
            try
            {
                var recipe = context.Recipes.FirstOrDefault(x => x.Id == recipeId);  // Ищем рецепт по ID
                if (recipe == null)
                    return new RepositoryResult<User?> { Error = RepositoryError.NotFound, Message = "The recipe was not found." };

                var user = context.Users.FirstOrDefault(x => x.Id == recipe.UserId);  // Ищем пользователя, связанного с рецептом
                return new RepositoryResult<User?> { Data = user, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<User?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the user by prescription." };
            }
        }

        // Получить пользователя по ID комментария
        public RepositoryResult<User?> GetUserByCommentId(int commentId)
        {
            try
            {
                var comment = context.Comments.FirstOrDefault(x => x.Id == commentId);  // Ищем комментарий по ID
                if (comment == null)
                    return new RepositoryResult<User?> { Error = RepositoryError.NotFound, Message = "The comment was not found." };

                var user = context.Users.FirstOrDefault(x => x.Id == comment.UserId);  // Ищем пользователя, связанного с комментарием
                return new RepositoryResult<User?> { Data = user, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<User?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the user by comment." };
            }
        }

        // Получить комментарии пользователя по его ID
        public RepositoryResult<List<Comment>> GetCommentsByUserId(int userId)
        {
            try
            {
                var comments = context.Comments.Where(x => x.UserId == userId).ToList();  // Получаем все комментарии пользователя
                return new RepositoryResult<List<Comment>> { Data = comments, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Comment>> { Error = RepositoryError.DatabaseUnavailable, Message = "User comments could not be received." };
            }
        }

        // Получить комментарии по ID рецепта
        public RepositoryResult<List<Comment>> GetCommentsByRecipeId(int recipeId)
        {
            try
            {
                var comments = context.Comments.Where(x => x.RecipeId == recipeId).ToList();  // Получаем все комментарии для рецепта
                return new RepositoryResult<List<Comment>> { Data = comments, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Comment>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get comments for the recipe." };
            }
        }

        // Получить теги по ID рецепта
        public RepositoryResult<List<Tag>> GetTagsByRecipeId(int recipeId)
        {
            try
            {
                var recipe = context.Recipes.Include(r => r.Tags) // Загружаем теги вместе с рецептом
                    .FirstOrDefault(x => x.Id == recipeId);  // Ищем рецепт по ID

                if (recipe == null)
                    return new RepositoryResult<List<Tag>> { Error = RepositoryError.NotFound, Message = "The recipe has not been found." };

                var tags = recipe.Tags.ToList();  // Получаем все теги для этого рецепта
                return new RepositoryResult<List<Tag>> { Data = tags, Error = RepositoryError.None };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<List<Tag>> { Error = RepositoryError.DatabaseUnavailable, Message = $"Couldn't get the tags for the recipe: {ex.Message}" };
            }
        }

        public RepositoryResult<bool> AddTagToRecipe(int recipeId, int tagId)
        {
            try
            {
                var recipe = context.Recipes.Include(r => r.Tags).FirstOrDefault(r => r.Id == recipeId);
                if (recipe == null) return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NotFound, Message = "Recipe not found" };

                var tag = context.Tags.FirstOrDefault(t => t.Id == tagId);
                if (tag == null) return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NotFound, Message = "Tag not found" };

                if (recipe.Tags.Contains(tag))
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.ValidationError, Message = "Tag already added to recipe" };

                recipe.Tags.Add(tag);
                context.SaveChanges();
                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None, Message = "Tag added to recipe" };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = $"Error: {ex.Message}" };
            }
        }

        public RepositoryResult<bool> RemoveTagFromRecipe(int recipeId, int tagId)
        {
            try
            {
                var recipe = context.Recipes.Include(r => r.Tags).FirstOrDefault(r => r.Id == recipeId);
                if (recipe == null) return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NotFound, Message = "Recipe not found" };

                var tag = context.Tags.FirstOrDefault(t => t.Id == tagId);
                if (tag == null) return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NotFound, Message = "Tag not found" };

                if (!recipe.Tags.Contains(tag))
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.ValidationError, Message = "Tag not found in recipe" };

                recipe.Tags.Remove(tag);
                context.SaveChanges();
                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None, Message = "Tag removed from recipe" };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = $"Error: {ex.Message}" };
            }
        }



    }
}

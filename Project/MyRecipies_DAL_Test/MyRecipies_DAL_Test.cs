using MyRecipies_DAL;

namespace MyRecipies_DAL_Test
{
    internal class Test
    {
        private static void Main(string[] args)
        {
            string CS = @"Server=(localdb)\mssqllocaldb; Database=MyRecipeAppTest; Trusted_Connection=True;";

            Init init = new Init(CS);
            Init.Execute(delete: true, create: true);
            int testNum = 6;

            switch (testNum)
            {
                case 1:
                    Console.WriteLine("== USER TESTS ==");

                    using (IRepository repo = Repository.Create(CS))
                    {
                        int userId = -1;

                        // 1. AddUser
                        {
                            Console.WriteLine("//1--- AddUser() ---");
                            var user = new User
                            {
                                Name = "TestUser",
                                Password = "12345",
                                Status = "active"
                            };

                            var result = repo.AddUser(user);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: AddUser");

                                var idResult = repo.GetUserIdByName(user.Name);
                                if (idResult.IsSuccess && idResult.Data.HasValue)
                                {
                                    userId = idResult.Data.Value;
                                    Console.WriteLine($"UserId: {userId}");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: {idResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddUser: {result.Message}");
                            }
                        }

                        // 2. GetAllUsers
                        {
                            Console.WriteLine("//2--- GetAllUsers() ---");
                            var result = repo.GetAllUsers();
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total users: {result.Data.Count}");
                                result.Data.ForEach(u =>
                                    Console.WriteLine($"User: Id={u.Id}, Name={u.Name}, Status={u.Status}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetAllUsers: {result.Message}");
                            }
                        }

                        // 3. GetUserById
                        {
                            Console.WriteLine("//3--- GetUserById() ---");
                            var result = repo.GetUserById(userId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                var user = result.Data;
                                Console.WriteLine($"OK: User found: Id={user.Id}, Name={user.Name}, Status={user.Status}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 4. GetUserIdByName
                        {
                            Console.WriteLine("//4--- GetUserIdByName() ---");
                            var result = repo.GetUserIdByName("TestUser");
                            if (result.IsSuccess && result.Data.HasValue)
                            {
                                Console.WriteLine($"OK: UserId = {result.Data.Value}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 5. UpdUser
                        {
                            Console.WriteLine("//5--- UpdUser() ---");
                            var userResult = repo.GetUserById(userId);
                            if (userResult.IsSuccess && userResult.Data != null)
                            {
                                var updatedUser = userResult.Data;
                                updatedUser.Name = "UpdatedUser";
                                updatedUser.Password = "newpass";
                                updatedUser.Status = "inactive";

                                var updateResult = repo.UpdUser(userId, updatedUser);
                                if (updateResult.IsSuccess)
                                {
                                    Console.WriteLine("OK: UpdUser");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: UpdUser: {updateResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetUserById before update: {userResult.Message}");
                            }
                        }

                        // 6. DelUser
                        {
                            Console.WriteLine("//6--- DelUser() ---");
                            var delResult = repo.DelUser(userId);
                            if (delResult.IsSuccess)
                            {
                                Console.WriteLine("OK: DelUser");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: DelUser: {delResult.Message}");
                            }
                        }
                    }
                    break;
                case 2:
                    Console.WriteLine("== COMMENT TESTS ==");

                    using (IRepository repo = Repository.Create(CS))
                    {
                        int commentId = -1;
                        int recipeId = 1;  // Пример id рецепта, используемого для комментариев
                        int userId = 1;    // Пример id пользователя, который оставляет комментарий

                        // 1. AddComment
                        {
                            Console.WriteLine("//1--- AddComment() ---");
                            var comment = new Comment
                            {
                                RecipeId = recipeId,
                                UserId = userId,
                                Message = "Test comment",
                                Date = DateTime.Now
                            };

                            var result = repo.AddComment(comment);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: AddComment");

                                var idResult = repo.GetCommentById(comment.Id);
                                if (idResult.IsSuccess && idResult.Data != null)
                                {
                                    commentId = idResult.Data.Id;
                                    Console.WriteLine($"CommentId: {commentId}");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: {idResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddComment: {result.Message}");
                            }
                        }

                        // 2. GetAllComments
                        {
                            Console.WriteLine("//2--- GetAllComments() ---");
                            var result = repo.GetAllComments();
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total comments: {result.Data.Count}");
                                result.Data.ForEach(c =>
                                    Console.WriteLine($"Comment: Id={c.Id}, RecipeId={c.RecipeId}, UserId={c.UserId}, Message={c.Message}, Date={c.Date}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetAllComments: {result.Message}");
                            }
                        }

                        // 3. GetCommentById
                        {
                            Console.WriteLine("//3--- GetCommentById() ---");
                            var result = repo.GetCommentById(commentId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                var comment = result.Data;
                                Console.WriteLine($"OK: Comment found: Id={comment.Id}, RecipeId={comment.RecipeId}, UserId={comment.UserId}, Message={comment.Message}, Date={comment.Date}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 4. UpdComment
                        {
                            Console.WriteLine("//4--- UpdComment() ---");
                            var commentResult = repo.GetCommentById(commentId);
                            if (commentResult.IsSuccess && commentResult.Data != null)
                            {
                                var updatedComment = commentResult.Data;
                                updatedComment.Message = "Updated comment message";
                                updatedComment.Date = DateTime.Now;

                                var updateResult = repo.UpdComment(commentId, updatedComment);
                                if (updateResult.IsSuccess)
                                {
                                    Console.WriteLine("OK: UpdComment");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: UpdComment: {updateResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetCommentById before update: {commentResult.Message}");
                            }
                        }

                        // 5. DelComment
                        {
                            Console.WriteLine("//5--- DelComment() ---");
                            var delResult = repo.DelComment(commentId);
                            if (delResult.IsSuccess)
                            {
                                Console.WriteLine("OK: DelComment");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: DelComment: {delResult.Message}");
                            }
                        }
                    }
                    break;
                case 3:
                    Console.WriteLine("== RECIPE TESTS ==");

                    using (IRepository repo = Repository.Create(CS))
                    {
                        int recipeId = -1;
                        int userId = 1;  // Пример id пользователя, который добавляет рецепт
                        string tag = "TestTag";  // Пример тега, который будет добавлен к рецепту

                        // 1. AddRecipe
                        {
                            Console.WriteLine("//1--- AddRecipe() ---");
                            var recipe = new Recipe
                            {
                                UserId = userId,
                                Name = "Test Recipe",
                                Description = "This is a test recipe.",
                                Tags = new List<Tag> { new Tag { Name = tag } }
                            };

                            var result = repo.AddRecipe(recipe);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: AddRecipe");

                                var idResult = repo.GetRecipeById(recipe.Id);
                                if (idResult.IsSuccess && idResult.Data != null)
                                {
                                    recipeId = idResult.Data.Id;
                                    Console.WriteLine($"RecipeId: {recipeId}");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: {idResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddRecipe: {result.Message}");
                            }
                        }

                        // 2. GetAllRecipes
                        {
                            Console.WriteLine("//2--- GetAllRecipes() ---");
                            var result = repo.GetAllRecipes();
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total recipes: {result.Data.Count}");
                                result.Data.ForEach(r =>
                                    Console.WriteLine($"Recipe: Id={r.Id}, Name={r.Name}, UserId={r.UserId}, Description={r.Description}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetAllRecipes: {result.Message}");
                            }
                        }

                        // 3. GetRecipeById
                        {
                            Console.WriteLine("//3--- GetRecipeById() ---");
                            var result = repo.GetRecipeById(recipeId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                var recipe = result.Data;
                                Console.WriteLine($"OK: Recipe found: Id={recipe.Id}, Name={recipe.Name}, UserId={recipe.UserId}, Description={recipe.Description}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 4. GetRecipeIdByName
                        {
                            Console.WriteLine("//4--- GetRecipeIdByName() ---");
                            var result = repo.GetRecipeIdByName("Test Recipe");
                            if (result.IsSuccess && result.Data.HasValue)
                            {
                                Console.WriteLine($"OK: RecipeId = {result.Data.Value}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 5. UpdRecipe
                        {
                            Console.WriteLine("//5--- UpdRecipe() ---");
                            var recipeResult = repo.GetRecipeById(recipeId);
                            if (recipeResult.IsSuccess && recipeResult.Data != null)
                            {
                                var updatedRecipe = recipeResult.Data;
                                updatedRecipe.Name = "Updated Test Recipe";
                                updatedRecipe.Description = "This is the updated recipe description.";

                                var updateResult = repo.UpdRecipe(recipeId, updatedRecipe);
                                if (updateResult.IsSuccess)
                                {
                                    Console.WriteLine("OK: UpdRecipe");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: UpdRecipe: {updateResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetRecipeById before update: {recipeResult.Message}");
                            }
                        }

                        // 6. DelRecipe
                        {
                            Console.WriteLine("//6--- DelRecipe() ---");
                            var delResult = repo.DelRecipe(recipeId);
                            if (delResult.IsSuccess)
                            {
                                Console.WriteLine("OK: DelRecipe");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: DelRecipe: {delResult.Message}");
                            }
                        }
                    }
                    break;
                case 4:
                    Console.WriteLine("== STEP TESTS ==");

                    using (IRepository repo = Repository.Create(CS))
                    {
                        int stepId = -1;
                        int recipeId = 1; // Пример id рецепта
                        string description = "This is a test step description"; // Пример описания шага

                        // 1. AddStep
                        {
                            Console.WriteLine("//1--- AddStep() ---");
                            var step = new Step
                            {
                                RecipeId = recipeId,
                                Description = description
                            };

                            var result = repo.AddStep(step);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: AddStep");

                                var idResult = repo.GetStepById(step.Id);
                                if (idResult.IsSuccess && idResult.Data != null)
                                {
                                    stepId = idResult.Data.Id;
                                    Console.WriteLine($"StepId: {stepId}");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: {idResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddStep: {result.Message}");
                            }
                        }

                        // 2. GetAllSteps
                        {
                            Console.WriteLine("//2--- GetAllSteps() ---");
                            var result = repo.GetAllSteps();
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total steps: {result.Data.Count}");
                                result.Data.ForEach(s =>
                                    Console.WriteLine($"Step: Id={s.Id}, RecipeId={s.RecipeId}, Description={s.Description}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetAllSteps: {result.Message}");
                            }
                        }

                        // 3. GetStepById
                        {
                            Console.WriteLine("//3--- GetStepById() ---");
                            var result = repo.GetStepById(stepId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                var step = result.Data;
                                Console.WriteLine($"OK: Step found: Id={step.Id}, RecipeId={step.RecipeId}, Description={step.Description}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 4. GetStepsByRecipeId
                        {
                            Console.WriteLine("//4--- GetStepsByRecipeId() ---");
                            var result = repo.GetStepsByRecipeId(recipeId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total steps for recipe {recipeId}: {result.Data.Count}");
                                result.Data.ForEach(s =>
                                    Console.WriteLine($"Step: Id={s.Id}, Description={s.Description}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetStepsByRecipeId: {result.Message}");
                            }
                        }

                        // 5. UpdStep
                        {
                            Console.WriteLine("//5--- UpdStep() ---");
                            var stepResult = repo.GetStepById(stepId);
                            if (stepResult.IsSuccess && stepResult.Data != null)
                            {
                                var updatedStep = stepResult.Data;
                                updatedStep.Description = "Updated step description";

                                var updateResult = repo.UpdStep(stepId, updatedStep);
                                if (updateResult.IsSuccess)
                                {
                                    Console.WriteLine("OK: UpdStep");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: UpdStep: {updateResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetStepById before update: {stepResult.Message}");
                            }
                        }

                        // 6. DelStep
                        {
                            Console.WriteLine("//6--- DelStep() ---");
                            var delResult = repo.DelStep(stepId);
                            if (delResult.IsSuccess)
                            {
                                Console.WriteLine("OK: DelStep");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: DelStep: {delResult.Message}");
                            }
                        }
                    }
                    break;
                case 5:
                    Console.WriteLine("== TAG TESTS ==");

                    using (IRepository repo = Repository.Create(CS))
                    {
                        int tagId = -1;
                        string tagName = "TestTag"; // Пример названия тега

                        // 1. AddTag
                        {
                            Console.WriteLine("//1--- AddTag() ---");
                            var tag = new Tag
                            {
                                Name = tagName
                            };

                            var result = repo.AddTag(tag);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: AddTag");

                                var idResult = repo.GetTagById(tag.Id);
                                if (idResult.IsSuccess && idResult.Data != null)
                                {
                                    tagId = idResult.Data.Id;
                                    Console.WriteLine($"TagId: {tagId}");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: {idResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddTag: {result.Message}");
                            }
                        }

                        // 2. GetAllTags
                        {
                            Console.WriteLine("//2--- GetAllTags() ---");
                            var result = repo.GetAllTags();
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total tags: {result.Data.Count}");
                                result.Data.ForEach(t =>
                                    Console.WriteLine($"Tag: Id={t.Id}, Name={t.Name}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetAllTags: {result.Message}");
                            }
                        }

                        // 3. GetTagById
                        {
                            Console.WriteLine("//3--- GetTagById() ---");
                            var result = repo.GetTagById(tagId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                var tag = result.Data;
                                Console.WriteLine($"OK: Tag found: Id={tag.Id}, Name={tag.Name}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 4. GetTagIdByName
                        {
                            Console.WriteLine("//4--- GetTagIdByName() ---");
                            var result = repo.GetTagIdByName(tagName);
                            if (result.IsSuccess && result.Data.HasValue)
                            {
                                Console.WriteLine($"OK: TagId = {result.Data.Value}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 5. UpdTag
                        {
                            Console.WriteLine("//5--- UpdTag() ---");
                            var tagResult = repo.GetTagById(tagId);
                            if (tagResult.IsSuccess && tagResult.Data != null)
                            {
                                var updatedTag = tagResult.Data;
                                updatedTag.Name = "UpdatedTag";

                                var updateResult = repo.UpdTag(tagId, updatedTag);
                                if (updateResult.IsSuccess)
                                {
                                    Console.WriteLine("OK: UpdTag");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: UpdTag: {updateResult.Message}");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: GetTagById before update: {tagResult.Message}");
                            }
                        }

                        // 6. DelTag
                        {
                            Console.WriteLine("//6--- DelTag() ---");
                            var delResult = repo.DelTag(tagId);
                            if (delResult.IsSuccess)
                            {
                                Console.WriteLine("OK: DelTag");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: DelTag: {delResult.Message}");
                            }
                        }
                    }
                    break;
                case 6:
                    Console.WriteLine("== MIX TESTS ==");

                    using (IRepository repo = new Repository(CS))
                    {
                        int recipeId = 1;
                        int userId = 1;
                        int commentId = 1;
                        int tagId = 1;

                        // 1. GetRecipeByStepId
                        {
                            Console.WriteLine("//1--- GetRecipeByStepId() ---");
                            var stepId = 1; // Пример ID шага
                            var result = repo.GetRecipeByStepId(stepId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                Console.WriteLine($"OK: Recipe found: Id={result.Data.Id}, Name={result.Data.Name}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 2. GetRecipeByCommentId
                        {
                            Console.WriteLine("//2--- GetRecipeByCommentId() ---");
                            var result = repo.GetRecipeByCommentId(commentId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                Console.WriteLine($"OK: Recipe found: Id={result.Data.Id}, Name={result.Data.Name}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 3. GetRecipesByUserId
                        {
                            Console.WriteLine("//3--- GetRecipesByUserId() ---");
                            var result = repo.GetRecipesByUserId(userId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total recipes: {result.Data.Count}");
                                result.Data.ForEach(r =>
                                    Console.WriteLine($"Recipe: Id={r.Id}, Name={r.Name}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 4. GetRecipesByTagId
                        {
                            Console.WriteLine("//4--- GetRecipesByTagId() ---");
                            var result = repo.GetRecipesByTagId(tagId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total recipes: {result.Data.Count}");
                                result.Data.ForEach(r =>
                                    Console.WriteLine($"Recipe: Id={r.Id}, Name={r.Name}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 5. GetStepsByRecipeId
                        {
                            Console.WriteLine("//5--- GetStepsByRecipeId() ---");
                            var result = repo.GetStepsByRecipeId(recipeId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total steps: {result.Data.Count}");
                                result.Data.ForEach(s =>
                                    Console.WriteLine($"Step: Id={s.Id}, Description={s.Description}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 6. GetUserByRecipeId
                        {
                            Console.WriteLine("//6--- GetUserByRecipeId() ---");
                            var result = repo.GetUserByRecipeId(recipeId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                Console.WriteLine($"OK: User found: Id={result.Data.Id}, Name={result.Data.Name}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 7. GetUserByCommentId
                        {
                            Console.WriteLine("//7--- GetUserByCommentId() ---");
                            var result = repo.GetUserByCommentId(commentId);
                            if (result.IsSuccess && result.Data != null)
                            {
                                Console.WriteLine($"OK: User found: Id={result.Data.Id}, Name={result.Data.Name}");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 8. GetCommentsByUserId
                        {
                            Console.WriteLine("//8--- GetCommentsByUserId() ---");
                            var result = repo.GetCommentsByUserId(userId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total comments: {result.Data.Count}");
                                result.Data.ForEach(c =>
                                    Console.WriteLine($"Comment: Id={c.Id}, Message={c.Message}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 9. GetCommentsByRecipeId
                        {
                            Console.WriteLine("//9--- GetCommentsByRecipeId() ---");
                            var result = repo.GetCommentsByRecipeId(recipeId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total comments: {result.Data.Count}");
                                result.Data.ForEach(c => Console.WriteLine($"Comment: Id={c.Id}, Message={c.Message}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        // 10. GetTagsByRecipeId
                        {
                            Console.WriteLine("//10--- GetTagsByRecipeId() ---");
                            var result = repo.GetTagsByRecipeId(recipeId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine($"Total tags: {result.Data.Count}");
                                result.Data.ForEach(t =>Console.WriteLine($"Tag: Id={t.Id}, Name={t.Name}"));
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: {result.Message}");
                            }
                        }

                        //для 11 пункта
                        {
                            Console.WriteLine("//1--- Create and Add Tag ---");
                            var tag = new Tag
                            {
                                Name = "TestTag" // Новый тег с названием
                            };

                            var addTagResult = repo.AddTag(tag); // Добавляем новый тег
                            if (addTagResult.IsSuccess)
                            {
                                Console.WriteLine($"OK: Tag created");

                                // Получаем ID тега для использования в последующих операциях
                                var tagResult = repo.GetTagIdByName("TestTag");
                                if (tagResult.IsSuccess && tagResult.Data.HasValue)
                                {
                                    tagId = tagResult.Data.Value;
                                    Console.WriteLine($"TagId: {tagId}");
                                }
                                else
                                {
                                    Console.WriteLine($"ERROR: {tagResult.Message}");
                                    return;
                                }
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddTag: {addTagResult.Message}");
                                return;
                            }
                        }

                        // 11. AddTagToRecipe
                        {
                            Console.WriteLine("//11--- AddTagToRecipe() ---");
                            var result = repo.AddTagToRecipe(recipeId, tagId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: AddTagToRecipe");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: AddTagToRecipe: {result.Message}");
                            }
                        }

                        // 12. RemoveTagFromRecipe
                        {
                            Console.WriteLine("//12--- RemoveTagFromRecipe() ---");
                            var result = repo.RemoveTagFromRecipe(recipeId, tagId);
                            if (result.IsSuccess)
                            {
                                Console.WriteLine("OK: RemoveTagFromRecipe");
                            }
                            else
                            {
                                Console.WriteLine($"ERROR: RemoveTagFromRecipe: {result.Message}");
                            }
                        }
                    }
                    break;
            }

            Console.WriteLine("---> Press any key to exit...");
            Console.ReadKey();
        }
    }
}

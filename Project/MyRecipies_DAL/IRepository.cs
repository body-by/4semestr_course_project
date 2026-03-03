namespace MyRecipies_DAL
{
    public enum RepositoryError
    {
        None,                                                   //нет ошибки
        NotFound,                                               //не найденно
        DatabaseUnavailable,                                    //база данных недоступна
        ValidationError,                                        //не подхдит по условию
        NoChangesSaved,                                         //сохранено ноль изменений в бд
    }//типы ошибок при работе репозитория

    public class RepositoryResult<T>
    {
        public T? Data { get; set; }                            //результат функции
        public RepositoryError Error { get; set; }              //тип ошибки
        public string? Message { get; set; }                    //Сообщение ошибки

        public bool IsSuccess => Error == RepositoryError.None; //успешный результат?
    }//результат функции репозитория

    public interface IRepository<T1, T2, T3, T4, T5> : IMix<T1, T2, T3, T4, T5>, IRecipe<T1>, IStep<T2>, IUser<T3>, IComment<T4>, ITag<T5> { }

    public interface IMix<T1, T2, T3, T4, T5>
    {
        /// <summary>
        /// Recipe methods
        /// </summary>
        RepositoryResult<T1?> GetRecipeByStepId(int stepId);                    // у каждого шага есть свой рецепт
        RepositoryResult<T1?> GetRecipeByCommentId(int commentId);              // у каждого комментария есть рецепт, под которым его оставили
        RepositoryResult<List<T1>> GetRecipesByUserId(int userId);              // у каждого пользователя может быть множество рецептов
        RepositoryResult<List<T1>> GetRecipesByTagId(int tagId);                // в каждом теге может быть несколько рецептов (многие ко многим)

        /// <summary>
        /// Step methods
        /// </summary>
        RepositoryResult<List<T2>> GetStepsByRecipeId(int recipeId);            // у каждого рецепта может быть несколько шагов

        /// <summary>
        /// User methods
        /// </summary>
        RepositoryResult<T3?> GetUserByRecipeId(int recipeId);                  // у каждого рецепта есть пользователь, который его добавил
        RepositoryResult<T3?> GetUserByCommentId(int commentId);                // у каждого комментария есть пользователь, который его добавил

        /// <summary>
        /// Comment methods
        /// </summary>
        RepositoryResult<List<T4>> GetCommentsByUserId(int userId);             // у каждого пользователя есть множество комментариев, которые он добавил
        RepositoryResult<List<T4>> GetCommentsByRecipeId(int recipeId);         // у каждого рецепта есть множество комментариев, которые под него добавили

        /// <summary>
        /// Tag methods
        /// </summary>
        RepositoryResult<List<T5>> GetTagsByRecipeId(int recipeId);             // в каждом рецепте может быть несколько тегов (многие ко многим)

        /// <summary>
        /// RecipeTag methods
        /// </summary>
        RepositoryResult<bool> AddTagToRecipe(int recipeId, int tagId);         // связать рецепт с тегом
        RepositoryResult<bool> RemoveTagFromRecipe(int recipeId, int tagId);    // удалить связь рецепта с тегом
    }

    public interface IUser<T> : IDisposable
    {
        RepositoryResult<List<T>> GetAllUsers();                       
        RepositoryResult<T?> GetUserById(int Id);                      
        RepositoryResult<int?> GetUserIdByName(string name);            
        RepositoryResult<bool> DelUser(int id);                          
        RepositoryResult<bool> AddUser(T user);                         
        RepositoryResult<bool> UpdUser(int id, T user);                 
    }

    public interface IComment<T> : IDisposable
    {
        RepositoryResult<List<T>> GetAllComments();
        RepositoryResult<T?> GetCommentById(int id);
        RepositoryResult<bool> DelComment(int id);
        RepositoryResult<bool> AddComment(T comment);
        RepositoryResult<bool> UpdComment(int id, T comment);
    }

    public interface IRecipe<T> : IDisposable
    {
        RepositoryResult<List<(string, string)>> GetAllRecipeIngredientsById(int id);
        RepositoryResult<List<T>> GetAllRecipes();
        RepositoryResult<T?> GetRecipeById(int id);
        RepositoryResult<int?> GetRecipeIdByName(string name);
        RepositoryResult<bool> DelRecipe(int id);
        RepositoryResult<bool> AddRecipe(T recipe);
        RepositoryResult<bool> UpdRecipe(int id, T recipe);
    }

    public interface IStep<T> : IDisposable
    {
        RepositoryResult<List<T>> GetAllSteps();
        RepositoryResult<T?> GetStepById(int id);
        RepositoryResult<bool> DelStep(int id);
        RepositoryResult<bool> AddStep(T step);
        RepositoryResult<bool> UpdStep(int id, T step);
    }

    public interface ITag<T> : IDisposable
    {
        RepositoryResult<List<T>> GetAllTags();
        RepositoryResult<T?> GetTagById(int id);
        RepositoryResult<int?> GetTagIdByName(string name);
        RepositoryResult<bool> DelTag(int id);
        RepositoryResult<bool> AddTag(T tag);
        RepositoryResult<bool> UpdTag(int id, T tag);
    }
}

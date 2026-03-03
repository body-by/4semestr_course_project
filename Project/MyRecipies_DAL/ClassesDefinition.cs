namespace MyRecipies_DAL
{
    public interface IRepository : IRepository<Recipe, Step, User, Comment, Tag> { }
    public class User  // пользователь
    {
        public User() { this.Name = string.Empty; this.Password = string.Empty; this.Status = string.Empty; this.BlackLitTags = string.Empty; }
        public int Id { get; set; }                             // id пользователя
        public string Name { get; set; }                        // имя пользователя
        public string Password { get; set; }                    // пароль пользователя
        public string Status { get; set; }                      // статус пользователя
        public string BlackLitTags { get; set; }                // категории, которые пользователю лучше не советовать
        public virtual bool Update(User user) 
        {
            this.Name = user.Name;
            this.Password = user.Password;
            this.Status = user.Status;
            this.BlackLitTags = user.BlackLitTags;
            return true;
        }
    }
    public class Comment  // комментарий
    {
        public Comment() { this.Message = string.Empty; }
        public int Id { get; set; }                             // id комментария
        public int? RecipeId { get; set; }                      // id рецепта //
        public int? UserId { get; set; }                        // id пользователя //
        public string Message { get; set; }                     // текст комментария
        public DateTime Date { get; set; }                      // дата комментария
        public virtual bool Update(Comment comment)
        {
            this.Message = comment.Message;
            this.Date = comment.Date;
            return true;
        }
    }
    public class Recipe  // рецепт
    {
        public Recipe() { this.Name = string.Empty; this.Description = string.Empty; this.Tags = new List<Tag>(); this.IngredientsStr = string.Empty; }
        public int Id { get; set; }                             // id рецепта
        public int? UserId { get; set; }                        // id его создателя //
        public string Name { get; set; }                        // название рецепта
        public string Description { get; set; }                 // описание рецепта
        public string? PhotoPath { get; set; }                  // путь к фотографии рецепта
        public virtual ICollection<Tag> Tags { get; set; }      // теги блда
        public string IngredientsStr { get; set; }              // игридиенты блюда. формат записи: Молоко-100г 
        public virtual bool Update(Recipe recipe)
        {
            this.Name = recipe.Name;
            this.Description = recipe.Description;
            this.PhotoPath = recipe.PhotoPath;
            this.Tags = recipe.Tags;
            this.IngredientsStr = recipe.IngredientsStr;
            return true;
        }
    }
    public class Step  // шаг приготовления
    {
        public Step() { this.Description = string.Empty; }
        public int Id { get; set; }                             // id шага
        public int RecipeId { get; set; }                       // id рецепта
        public string Description { get; set; }                 // описание шага
        public string? PhotoPath { get; set; }                  // путь к фотографии шага
        public virtual bool Update(Step step)
        {
            this.Description = step.Description;
            this.PhotoPath = step.PhotoPath;
            return true;
        }
    }
    public class Tag  // тег рецепта
    {
        public Tag() { this.Name = string.Empty; this.Recipes = new List<Recipe>(); }
        public int Id { get; set; }                             // id тега
        public string Name { get; set; }                        // название категории тега
        public virtual ICollection<Recipe> Recipes { get; set; }// рецепты тега
        public virtual bool Update(Tag tag)
        {
            this.Name = tag.Name;
            return true;
        }
    }


}

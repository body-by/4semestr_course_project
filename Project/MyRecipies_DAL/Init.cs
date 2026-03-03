using System;
using System.Collections.Generic;
using MyRecipies_DAL;

namespace MyRecipies_DAL
{
    public class Init
    {
        static string connstring = @"Server=(localdb)\mssqllocaldb; Database=MyRecipeAppTest; Trusted_Connection=True;";
        public Init() { }
        public Init(string conn) { connstring = conn; }

        public static void Execute(bool delete = true, bool create = true)
        {
            using var context = new Context(connstring);
            if (delete) context.Database.EnsureDeleted();
            if (create) context.Database.EnsureCreated();

            // Пользователи
            var user1 = new User { Name = "Alice", Password = "password123", Status = "Admin" };
            var user2 = new User { Name = "Bob", Password = "qwerty", Status = "User" };

            context.Users.AddRange(user1, user2);
            context.SaveChanges();

            // Рецепты
            var recipe1 = new Recipe
            {
                Name = "Пельмени",
                Description = "Классические сибирские пельмени",
                PhotoPath = "D:/21936-ed4_wide.jpg",
                UserId = user1.Id
            };
            var recipe2 = new Recipe
            {
                Name = "Борщ",
                Description = "Сытный украинский борщ",
                PhotoPath = "D:/21936-ed4_wide.jpg",
                UserId = user2.Id
            };

            context.Recipes.AddRange(recipe1, recipe2);
            context.SaveChanges();

            // Шаги
            var step1 = new Step { RecipeId = recipe1.Id, Description = "Замесить тесто", PhotoPath = null };
            var step2 = new Step { RecipeId = recipe1.Id, Description = "Слепить пельмени", PhotoPath = null };
            var step3 = new Step { RecipeId = recipe2.Id, Description = "Отварить свеклу", PhotoPath = null };

            context.Steps.AddRange(step1, step2, step3);
            context.SaveChanges();

            // Теги
            var tag1 = new Tag { Name = "Русская кухня" };
            var tag2 = new Tag { Name = "На обед" };

            context.Tags.AddRange(tag1, tag2);
            context.SaveChanges();

            // Привязка тегов к рецептам (many-to-many)
            recipe1.Tags.Add(tag1);
            recipe1.Tags.Add(tag2);
            recipe2.Tags.Add(tag2);
            context.SaveChanges();

            // Комментарии
            var comment1 = new Comment
            {
                RecipeId = recipe1.Id,
                UserId = user2.Id,
                Message = "Очень вкусно!",
                Date = DateTime.Now
            };
            var comment2 = new Comment
            {
                RecipeId = recipe2.Id,
                UserId = user1.Id,
                Message = "Добавил немного чеснока, получилось лучше",
                Date = DateTime.Now
            };

            context.Comments.AddRange(comment1, comment2);
            context.SaveChanges();

            Console.WriteLine("Создание экземпляров готово!");
        }
    }
}

using Microsoft.EntityFrameworkCore;

namespace MyRecipies_DAL
{
    public class Context : DbContext
    {
        public string? ConnectionString { get; private set; } = null;
        public Context(string connString) : base() { this.ConnectionString = connString; }
        public Context() : base() { }
        public DbSet<User> Users { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Step> Steps { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (this.ConnectionString is null) ConnectionString = @"Server=(localdb)\mssqllocaldb; Database=MyRecipeAppTest; Trusted_Connection=True;";
            optionsBuilder.UseSqlServer(ConnectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //надо написать не забыть условие, что если только p.RecipeId и p.UserId равны null то, только тогда комментарий удаляется
            modelBuilder.Entity<User>(e => { 
                e.ToTable("Users").HasKey(p => p.Id);
                e.Property(p => p.Name).IsRequired().HasMaxLength(100);
                e.Property(p => p.Password).IsRequired().HasMaxLength(128);
                e.Property(p => p.Status).IsRequired().HasMaxLength(20);
                e.Property(p => p.BlackLitTags).IsRequired().HasMaxLength(999);
            });// Конфигурация User
           
            modelBuilder.Entity<Comment>(e => { 
                e.ToTable("Comments").HasKey(p => p.Id);
                e.HasOne<Recipe>().WithMany().HasForeignKey(p => p.RecipeId).OnDelete(DeleteBehavior.SetNull);  //Сам комментарий останется в базе (но будет "оторван" от рецепта).
                e.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.SetNull);      //Комментарий сохранится, но без автора.
                e.Property(p => p.Message).IsRequired().HasMaxLength(1000);
                e.Property(p => p.Date).IsRequired();
            }); // Конфигурация Comment

            modelBuilder.Entity<Recipe>(e => { 
                e.ToTable("Recipes").HasKey(p => p.Id);
                e.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.SetNull);//Связь с User; .WithMany() это многие РЕЦЕПТЫ с одним Юзером
                e.Property(p => p.Name).IsRequired().HasMaxLength(100);
                e.Property(p => p.Description).IsRequired().HasMaxLength(2000);
                e.Property(p => p.PhotoPath).HasMaxLength(255);
                e.Property(p => p.IngredientsStr).IsRequired();
            });// Конфигурация Recipe

            modelBuilder.Entity<Step>(e => { 
                e.ToTable("Steps").HasKey(p => p.Id);
                e.HasOne<Recipe>().WithMany().HasForeignKey(p => p.RecipeId).OnDelete(DeleteBehavior.Cascade);
                e.Property(p => p.Description).IsRequired().HasMaxLength(2000);
                e.Property(p => p.PhotoPath).HasMaxLength(255);
            });// Конфигурация Step

            modelBuilder.Entity<Tag>(e => { 
                e.ToTable("Tags").HasKey(p => p.Id);
                e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            });// Конфигурация Tag

            modelBuilder.Entity<Recipe>().HasMany(r => r.Tags).WithMany(t => t.Recipes).UsingEntity(j => j.ToTable("RecipeTags")); //  MANY-TO-MANY: Recipe <-> Tag

            base.OnModelCreating(modelBuilder);
        }
    }
}

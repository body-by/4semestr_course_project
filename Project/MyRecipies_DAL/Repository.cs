namespace MyRecipies_DAL
{
    public partial class Repository : IRepository
    {
        Context context;
        public Repository() { this.context = new Context(); }
        public Repository(string connectionString) { this.context = new Context(connectionString); }

        public static IRepository Create() { return new Repository(); }
        public static IRepository Create(string connectionString) { return new Repository(connectionString); }

        public void Dispose() => context?.Dispose(); //?
    }
}

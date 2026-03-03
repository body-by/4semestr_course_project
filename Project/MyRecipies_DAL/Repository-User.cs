namespace MyRecipies_DAL
{
    public partial class Repository : IRepository
    {
        public RepositoryResult<List<User>> GetAllUsers()
        {
            try
            {
                var users = context.Users.ToList();
                return new RepositoryResult<List<User>> { Data = users, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<User>> { Error = RepositoryError.DatabaseUnavailable, Message = "Failed to get users." };
            }
        }

        public RepositoryResult<User?> GetUserById(int id)
        {
            try
            {
                var user = context.Users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                    return new RepositoryResult<User?> { Error = RepositoryError.NotFound, Message = $"The user with id = {id} was not found." };

                return new RepositoryResult<User?> { Data = user, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<User?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the user." };
            }
        }

        public RepositoryResult<int?> GetUserIdByName(string name)
        {
            try
            {
                var user = context.Users.FirstOrDefault(x => x.Name == name);
                if (user == null)
                    return new RepositoryResult<int?> { Error = RepositoryError.NotFound, Message = $"The user with the name {name} was not found." };

                return new RepositoryResult<int?> { Data = user.Id, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<int?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the user ID." };
            }
        }

        public RepositoryResult<bool> DelUser(int id)
        {
            try
            {
                var userResult = GetUserById(id);
                if (!userResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = userResult.Error, Message = userResult.Message };

                context.Users.Remove(userResult.Data);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "User could not be deleted." };
            }
        }

        public RepositoryResult<bool> AddUser(User user)
        {
            try
            {
                context.Users.Add(user);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "User could not be added." };
            }
        }

        public RepositoryResult<bool> UpdUser(int id, User user)
        {
            try
            {
                var userResult = GetUserById(id);
                if (!userResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = userResult.Error, Message = userResult.Message };

                var existingUser = userResult.Data;
                existingUser.Update(user);

                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Error = RepositoryError.DatabaseUnavailable, Message = "The user could not be updated." };
            }
        }
    }
}

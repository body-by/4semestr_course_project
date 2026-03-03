namespace MyRecipies_DAL
{
    public partial class Repository : IRepository
    {
        public RepositoryResult<List<Comment>> GetAllComments()
        {
            try
            {
                var comments = context.Comments.ToList();  // Получаем все комментарии
                return new RepositoryResult<List<Comment>> { Data = comments, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Comment>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get any comments." };
            }
        }

        public RepositoryResult<Comment?> GetCommentById(int id)
        {
            try
            {
                var comment = context.Comments.FirstOrDefault(x => x.Id == id);  // Получаем комментарий по ID
                if (comment == null)
                    return new RepositoryResult<Comment?> { Error = RepositoryError.NotFound, Message = $"The comment with id = {id} was not found." };

                return new RepositoryResult<Comment?> { Data = comment, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<Comment?> { Error = RepositoryError.DatabaseUnavailable, Message = "It was not possible to get a comment." };
            }
        }

        public RepositoryResult<bool> DelComment(int id)
        {
            try
            {
                var commentResult = GetCommentById(id);
                if (!commentResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = commentResult.Error, Message = commentResult.Message };

                context.Comments.Remove(commentResult.Data);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "No changes were saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't delete comment." };
            }
        }

        public RepositoryResult<bool> AddComment(Comment comment)
        {
            try
            {
                context.Comments.Add(comment);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "No changes were saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't add a comment." };
            }
        }

        public RepositoryResult<bool> UpdComment(int id, Comment comment)
        {
            try
            {
                var commentResult = GetCommentById(id);
                if (!commentResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = commentResult.Error, Message = commentResult.Message };

                var existingComment = commentResult.Data;
                existingComment.Update(comment);

                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't update comment." };
            }
        }
    }
}

namespace MyRecipies_DAL
{
    public partial class Repository : IRepository
    {
        // Получить все теги
        public RepositoryResult<List<Tag>> GetAllTags()
        {
            try
            {
                var tags = context.Tags.ToList();  // Получаем все теги из базы данных
                return new RepositoryResult<List<Tag>> { Data = tags, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Tag>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the tags." };
            }
        }

        // Получить тег по его ID
        public RepositoryResult<Tag?> GetTagById(int id)
        {
            try
            {
                var tag = context.Tags.FirstOrDefault(x => x.Id == id);  // Получаем тег по ID
                if (tag == null)
                    return new RepositoryResult<Tag?> { Error = RepositoryError.NotFound, Message = $"The tag with id = {id} was not found." };

                return new RepositoryResult<Tag?> { Data = tag, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<Tag?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the tag." };
            }
        }

        // Получить ID тега по его имени
        public RepositoryResult<int?> GetTagIdByName(string name)
        {
            try
            {
                var tag = context.Tags.FirstOrDefault(x => x.Name == name);  // Получаем тег по имени
                if (tag == null)
                    return new RepositoryResult<int?> { Error = RepositoryError.NotFound, Message = $"The tag with the name {name} was not found." };

                return new RepositoryResult<int?> { Data = tag.Id, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<int?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the tag ID." };
            }
        }

        // Удалить тег по его ID
        public RepositoryResult<bool> DelTag(int id)
        {
            try
            {
                var tagResult = GetTagById(id);  // Получаем тег по ID
                if (!tagResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = tagResult.Error, Message = tagResult.Message };

                context.Tags.Remove(tagResult.Data);  // Удаляем тег
                var changesSaved = context.SaveChanges() > 0;  // Сохраняем изменения
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "No changes were saved" +
                        "." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't delete the tag." };
            }
        }

        // Добавить новый тег
        public RepositoryResult<bool> AddTag(Tag tag)
        {
            try
            {
                context.Tags.Add(tag);  // Добавляем новый тег в контекст
                var changesSaved = context.SaveChanges() > 0;  // Сохраняем изменения
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't add tag." };
            }
        }

        // Обновить существующий тег по его ID
        public RepositoryResult<bool> UpdTag(int id, Tag tag)
        {
            try
            {
                var tagResult = GetTagById(id);  // Получаем тег по ID
                if (!tagResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = tagResult.Error, Message = tagResult.Message };

                var existingTag = tagResult.Data;
                existingTag.Update(tag);  // Обновляем данные тега

                var changesSaved = context.SaveChanges() > 0;  // Сохраняем изменения
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "Not a single change was saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Error = RepositoryError.DatabaseUnavailable, Message = "The tag could not be updated." };
            }
        }
    }
}

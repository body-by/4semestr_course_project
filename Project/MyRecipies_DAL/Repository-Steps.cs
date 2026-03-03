namespace MyRecipies_DAL
{
    public partial class Repository : IRepository
    {
        public RepositoryResult<List<Step>> GetAllSteps()
        {
            try
            {
                var steps = context.Steps.ToList();  // Получаем все шаги
                return new RepositoryResult<List<Step>> { Data = steps, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<List<Step>> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get the steps." };
            }
        }

        public RepositoryResult<Step?> GetStepById(int id)
        {
            try
            {
                var step = context.Steps.FirstOrDefault(x => x.Id == id);  // Получаем шаг по ID
                if (step == null)
                    return new RepositoryResult<Step?> { Error = RepositoryError.NotFound, Message = $"Step with id = {id} not found." };

                return new RepositoryResult<Step?> { Data = step, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<Step?> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't get a step." };
            }
        }

        public RepositoryResult<bool> DelStep(int id)
        {
            try
            {
                var stepResult = GetStepById(id);
                if (!stepResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = stepResult.Error, Message = stepResult.Message };

                context.Steps.Remove(stepResult.Data);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "No changes were saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't delete step." };
            }
        }

        public RepositoryResult<bool> AddStep(Step step)
        {
            try
            {
                context.Steps.Add(step);
                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "No changes were saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Data = false, Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't add a step." };
            }
        }

        public RepositoryResult<bool> UpdStep(int id, Step step)
        {
            try
            {
                var stepResult = GetStepById(id);
                if (!stepResult.IsSuccess)
                    return new RepositoryResult<bool> { Data = false, Error = stepResult.Error, Message = stepResult.Message };

                var existingStep = stepResult.Data;
                existingStep.Update(step);

                var changesSaved = context.SaveChanges() > 0;
                if (!changesSaved)
                    return new RepositoryResult<bool> { Data = false, Error = RepositoryError.NoChangesSaved, Message = "No changes were saved." };

                return new RepositoryResult<bool> { Data = true, Error = RepositoryError.None };
            }
            catch (Exception)
            {
                return new RepositoryResult<bool> { Error = RepositoryError.DatabaseUnavailable, Message = "Couldn't update the step." };
            }
        }
    }
}


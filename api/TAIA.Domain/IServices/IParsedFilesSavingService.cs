using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.Domain.IServices
{
    public interface IParsedFilesSavingService<TModel> where TModel : FileModel
    {
        Task<OperationResult<TimeReportsResult>> SaveParsedAsync(
            ParsedFilesOutput<TModel> parsedModelsInFiles, AppUserEntity currentUser);
    }
}

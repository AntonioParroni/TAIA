using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.Domain.IServices
{
    public interface IFilesParsingService<TModel> where TModel : FileModel
    {
        Task<OperationResult<ParsedFilesOutput<TModel>>> ParseFilesAsync(
            IEnumerable<BasicFileInfo> fileInfos, CancellationToken cancellationToken);
    }
}

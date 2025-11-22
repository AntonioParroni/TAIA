using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.Domain.IServices
{
    public interface IFilesProcessingService
    {
        Task<OperationResult<TimeReportsResult>> ProcessFilesAsync(IEnumerable<BasicFileInfo> fileInfos,
            AppUserEntity currentUser, CancellationToken cancellationToken);

        Task<OperationResult<TimeReportsResult>> ProcessZippedFilesAsync(IEnumerable<BasicFileInfo> zipFileInfosDispose,
            AppUserEntity currentUser, CancellationToken cancellationToken);
    }
}

using System.Collections.Generic;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IServices;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.App.Services
{
    public class HiBobFilesProcessingService : IFilesProcessingService
    {
        private readonly IFilesParsingService<HiBobFileModel> parsingService;
        private readonly IParsedFilesSavingService<HiBobFileModel> savingService;

        public HiBobFilesProcessingService(IFilesParsingService<HiBobFileModel> parser, IParsedFilesSavingService<HiBobFileModel> saver)
        {
            parsingService = parser;
            savingService = saver;
        }

        public async Task<OperationResult<TimeReportsResult>> ProcessFilesAsync(IEnumerable<BasicFileInfo> fileInfos, AppUserEntity currentUser, CancellationToken cancellationToken)
        {
            var parsingResult = await parsingService.ParseFilesAsync(fileInfos, cancellationToken);

            if (parsingResult.IsOperationOK) return await savingService.SaveParsedAsync(parsingResult.ProcessingOutput, currentUser);
            else return OperationResult<TimeReportsResult>.Error(parsingResult.ResultMessage);
        }
        
        public async Task<OperationResult<TimeReportsResult>> ProcessZippedFilesAsync(IEnumerable<BasicFileInfo> zipFileInfosDispose, AppUserEntity currentUser, CancellationToken cancellationToken)
        {
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            List<ZipArchive> zipStreamsToDispose = new List<ZipArchive>();

            foreach (BasicFileInfo zipFileInfo in zipFileInfosDispose)
            {
                // we will dispose streams manually later
                var zipStream = new ZipArchive(zipFileInfo.FStream);
                zipStreamsToDispose.Add(zipStream);

                foreach (var entry in zipStream.Entries)
                {
                    // check and skip if folder
                    if (entry.Name == "" && entry.FullName.EndsWith("/")) continue;

                    string name = entry.FullName + " in " + zipFileInfo.FName;

                    // VALIDATION ERROR: check for empty file in zip
                    using (var testStream = entry.Open())
                    {
                        if (testStream.ReadByte() == -1)
                            return OperationResult<TimeReportsResult>.Error("Empty file detected: " + name);
                    }

                    fileInfos.Add(new BasicFileInfo(name, entry.Open()));
                }
            }

            var result = await ProcessFilesAsync(fileInfos, currentUser, cancellationToken);

            // dispose streams manually after parsing and saving
            foreach (ZipArchive zipStream in zipStreamsToDispose) zipStream.Dispose();
            foreach (BasicFileInfo zipFileInfo in zipFileInfosDispose) zipFileInfo.Dispose();

            return result;
        }
    }
}

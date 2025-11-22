using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TAIA.Domain.IServices;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.App.Services
{
    public class HiBobFilesParsingService<TModel> : IFilesParsingService<TModel> where TModel : HiBobFileModel
    {
        public HiBobFilesParsingService()
        {
            csvParserConfig = new CsvConfiguration(CultureInfo.InvariantCulture);
            csvParserConfig.PrepareHeaderForMatch = args => args.Header.Replace(" ", "").ToLower();
        }

        private readonly CsvConfiguration csvParserConfig;

        public async Task<OperationResult<ParsedFilesOutput<TModel>>> ParseFilesAsync(IEnumerable<BasicFileInfo> fileInfos, CancellationToken cancellationToken)
        {
            //storage for parsed models binded to the name of the file they are parsed from
            var parsedModelsInFiles = new ParsedFilesOutput<TModel>();

            foreach (BasicFileInfo fileInfo in fileInfos)
            {
                List<TModel> parsedModelsInFile = new List<TModel>();

                using (var stream = fileInfo.FStream)
                {
                    // VALIDATION ERROR 1: empty file (NOT ZIPPED !!!)
                    if(stream.CanSeek)
                    {
                        if(stream.ReadByte() == -1)
                            return OperationResult<ParsedFilesOutput<TModel>>.Error("Empty file detected: " + fileInfo.FName);

                        stream.Position = 0;
                    }

                    using (TextReader reader = new StreamReader(stream))
                    {
                        CsvReader csvReader = new CsvReader(reader, csvParserConfig);
                        try
                        {
                            await foreach (TModel m in csvReader.GetRecordsAsync<TModel>(cancellationToken))
                            {
                                if(m.Duration <= 0)
                                    // VALIDATION ERROR 2: duration is zero or less
                                    return OperationResult<ParsedFilesOutput<TModel>>.Error("Duration is zero or less in file: " + fileInfo.FName);
                                
                                parsedModelsInFile.Add(m);
                            }
                        }
                        catch (Exception)
                        {
                            // VALIDATION ERROR 3: file with wrong structure that cannot be parsed
                            return OperationResult<ParsedFilesOutput<TModel>>.Error("Incorrect file detected: " + fileInfo.FName);
                        }
                    }
                }

                // VALIDATION ERROR 4: file with right structure but without any data rows
                if (parsedModelsInFile.Count == 0)
                    return OperationResult<ParsedFilesOutput<TModel>>.Error("No data rows in file: " + fileInfo.FName);

                parsedModelsInFiles.AddParsedFile(fileInfo.FName, parsedModelsInFile);
            }

            // VALIDATION OK
            return OperationResult<ParsedFilesOutput<TModel>>.Ok("Pasring successfull", parsedModelsInFiles);
        }
    }
}

using System.Collections.Generic;
using TAIA.Domain.Models.FileModels;

namespace TAIA.Domain.Models.Outputs
{
    public class ParsedFilesOutput<TModel> : ProcessingOutput where TModel : FileModel
    {
        public ParsedFilesOutput()
        {
            ParsedFiles = new List<(string fileName, IEnumerable<TModel> parsedModels)>();
        }

        public void AddParsedFile(string fileName, IEnumerable<TModel> parsedEntries)
        {
            ParsedFiles.Add((fileName, parsedEntries));
        }
        
        //collection of tuples (fileName - collection of parsed models from this file)
        public List<(string fileName, IEnumerable<TModel> parsedModels)> ParsedFiles { get; set; }
    }
}

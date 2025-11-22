namespace TAIA.Domain.Models.Outputs
{
    public class PdfResult: ProcessingOutput 
    {
        public string FileName { get; }
        public byte[] FileContent { get; }

        public PdfResult(string fileName, byte[] fileContent)
        {
            FileContent = fileContent;
            FileName = fileName;
        }
    }
}

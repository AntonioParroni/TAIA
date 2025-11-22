using System;
using System.IO;

namespace TAIA.Domain.Models.FileModels
{
    public class BasicFileInfo : IDisposable
    {
        public string FName { get; set; }
        public Stream FStream { get; set; }

        public BasicFileInfo(string fName, Stream fStream)
        {
            FName = fName;
            FStream = fStream;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (FStream != null) FStream.Dispose();
        }
    }
}

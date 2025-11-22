using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TAIA.App.Services;
using TAIA.Domain.Models;
using TAIA.Domain.Models.FileModels;
using System.Linq;
using Xunit;

namespace TAIA.App.Tests.UnitTests
{
    public class HiBobFilesParsingTests
    {
        private readonly HiBobFilesParsingService<HiBobFileModel> parsingService;

        public HiBobFilesParsingTests()
        {
            parsingService = new HiBobFilesParsingService<HiBobFileModel>();
        }

        private const string HiBobSingleRowCSV =
        "Display name,Date,Day,Start time,End time,hours worked,Duration,Comment,Reason,manually edit"
        + "\nAddie Thomas,2021-08-09,Monday,11:00,17:00,06:00,6.0, comments here,Project2,Yes";

        private const string HiBobMultipleRowsCSV =
            "Display name,Date, Day,Start time,end Time,hours worked,Duration,Comment,Reason,manually edit"
            + "\nSteven Stanley,2021-07-20, Tuesday,08:00,12:00,04:00,4.0,,Project3,Yes"
            + "\nSteven Stanley,2021-07-21, Wednesday,10:00,15:00,05:00,5.0,some comment,Project3,Yes"
            + "\nSteven Stanley,2021-07-22,Thursday ,12:00,19:00,07:00,7.0,, Project4, Yes";

        private const string HoBobNoDataCSV =
            "Display name,Date, Day,Start time,end Time,hours worked,Duration,Comment,Reason,manually edit";

        private const string HiBobDirationLessThanZeroCSV =
        "Display name,Date,Day,Start time,End time,hours worked,Duration,Comment,Reason,manually edit"
        + "\nAddie Thomas,2021-08-09,Monday,11:00,17:00,06:00,-7, comments here,Project2,Yes";

        private const string NonCSV = "abc=de$f4534 gbb)";


        [Fact]
        public async Task ParseFile_SingleRow_ReturnsParsedItems()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes(HiBobSingleRowCSV);
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("test.csv", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            Assert.Single(result.ProcessingOutput.ParsedFiles[0].parsedModels);
        }


        [Fact]
        public async Task ParseFile_MultipleRows_ReturnsParsedItems()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes(HiBobMultipleRowsCSV);
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("test.csv", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            int entriesExpected = 3;
            int entriesActual = result.ProcessingOutput.ParsedFiles[0].parsedModels.Count();

            Assert.Equal(entriesExpected, entriesActual);
        }


        [Fact]
        public async Task ParseFile_WrongExtension_ReturnsParsedItems()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes(HiBobMultipleRowsCSV);
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("test.jpeg", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            int entriesExpected = 3;
            int entriesActual = result.ProcessingOutput.ParsedFiles[0].parsedModels.Count();

            Assert.Equal(entriesExpected, entriesActual);
        }


        [Fact]
        public async Task ParseSeveralFiles_ReturnsParsedItems()
        {
            // Arrange
            byte[] sBytes1 = Encoding.UTF8.GetBytes(HiBobSingleRowCSV);
            byte[] sBytes2 = Encoding.UTF8.GetBytes(HiBobMultipleRowsCSV);

            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("test1.csv", new MemoryStream(sBytes1)));
            fileInfos.Add(new BasicFileInfo("test2.csv", new MemoryStream(sBytes2)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            int filesExpected = 2;
            int filesActual = result.ProcessingOutput.ParsedFiles.Count;

            Assert.Equal(filesExpected, filesActual);

            int entriesExpected = 4;
            int entriesActual = 0;
            foreach(var data in result.ProcessingOutput.ParsedFiles) entriesActual += data.parsedModels.Count();

            Assert.Equal(entriesExpected, entriesActual);
        }


        [Fact]
        public async Task ParseFile_WrongData_ReturnsErrorMsg()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes(NonCSV);
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("file.pdf", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            Assert.False(result.IsOperationOK);
        }


        [Fact]
        public async Task ParseFile_NoData_ReturnsErrorMsg()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes(HoBobNoDataCSV);
            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("file.csv", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            Assert.False(result.IsOperationOK);
        }


        [Fact]
        public async Task ParseMixedFiles_ReturnsErrorMsg()
        {
            // Arrange
            byte[] sBytes1 = Encoding.UTF8.GetBytes(HiBobSingleRowCSV);
            byte[] sBytes2 = Encoding.UTF8.GetBytes(HiBobMultipleRowsCSV);
            byte[] sBytes3 = Encoding.UTF8.GetBytes(HoBobNoDataCSV);

            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("test1.csv", new MemoryStream(sBytes1)));
            fileInfos.Add(new BasicFileInfo("test2.csv", new MemoryStream(sBytes2)));
            fileInfos.Add(new BasicFileInfo("wrongFile", new MemoryStream(sBytes3)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            Assert.False(result.IsOperationOK);
        }


        [Fact]
        public async Task ParseEmptyFile_ReturnsErrorMsg()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes("");

            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("file", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            Assert.False(result.IsOperationOK);
        }

        [Fact]
        public async Task ParseFile_DurationLessThanZero_ReturnsErrorMsg()
        {
            // Arrange
            byte[] sBytes = Encoding.UTF8.GetBytes(HiBobDirationLessThanZeroCSV);

            List<BasicFileInfo> fileInfos = new List<BasicFileInfo>();

            fileInfos.Add(new BasicFileInfo("data.csv", new MemoryStream(sBytes)));

            CancellationTokenSource cancelTokenSource = new CancellationTokenSource();

            // Act
            var result = await parsingService.ParseFilesAsync(fileInfos, cancelTokenSource.Token);

            //Assert
            Assert.False(result.IsOperationOK);
        }
    }
}

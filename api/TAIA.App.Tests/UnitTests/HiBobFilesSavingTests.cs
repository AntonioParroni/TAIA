using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.App.Services;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;
using Xunit;

namespace TAIA.App.Tests.UnitTests
{
    public class HiBobFilesSavingTests
    {
        private readonly HiBobFilesSavingService<HiBobFileModel> savingService;

        private readonly Mock<IPeopleRepository> moqPeople;
        private readonly Mock<IProjectsRepository> moqProjects;
        private readonly Mock<ITimeReportsRepository> moqTimeReport;
        private readonly Mock<IReportedHoursRepository> moqReportedHours;

        private readonly ParsedFilesOutput<HiBobFileModel> HiBobParsed_SingleFile_SingleModel;
        private readonly ParsedFilesOutput<HiBobFileModel> HiBobParsed_SingleFile_MultipleModels;
        private readonly ParsedFilesOutput<HiBobFileModel> HiBobParsed_MultipleFiles;

        private readonly AppUserEntity AppUser = new AppUserEntity("someguy@unseen.is", "Johnny English");

        public HiBobFilesSavingTests()
        {
            HiBobParsed_SingleFile_SingleModel = new ParsedFilesOutput<HiBobFileModel>();
            HiBobParsed_SingleFile_SingleModel.AddParsedFile("file1.csv",
                new List<HiBobFileModel>(new HiBobFileModel[]
                {
                    new HiBobFileModel
                    {
                        DisplayName = "Person_1",
                        Date = new DateTime(2021, 8, 10),
                        Duration = 1,
                        Reason = "Project_1"
                    }
                }));

            HiBobParsed_SingleFile_MultipleModels = new ParsedFilesOutput<HiBobFileModel>();
            HiBobParsed_SingleFile_MultipleModels.AddParsedFile("file1.csv",
                new List<HiBobFileModel>(new HiBobFileModel[]
                {
                    new HiBobFileModel
                    {
                        DisplayName = "Person_1",
                        Date = new DateTime(2020, 11, 15),
                        Duration = 3,
                        Reason = "Project_1"
                    },
                    new HiBobFileModel
                    {
                        DisplayName = "Person_2",
                        Date = new DateTime(2021, 3, 11),
                        Duration = 7,
                        Reason = "Project_2"
                    },
                    new HiBobFileModel
                    {
                        DisplayName = "Person_3",
                        Date = new DateTime(2021, 8, 4),
                        Duration = 2,
                        Reason = "Project_3"
                    }
                }));

            HiBobParsed_MultipleFiles = new ParsedFilesOutput<HiBobFileModel>();
            HiBobParsed_MultipleFiles.AddParsedFile("file1.csv",
                new List<HiBobFileModel>(new HiBobFileModel[]
                {
                    new HiBobFileModel
                    {
                        DisplayName = "Person_1",
                        Date = new DateTime(2020, 11, 15),
                        Duration = 3,
                        Reason = "Project_1"
                    },
                    new HiBobFileModel
                    {
                        DisplayName = "Person_2",
                        Date = new DateTime(2021, 3, 11),
                        Duration = 7,
                        Reason = "Project_2"
                    },
                    new HiBobFileModel
                    {
                        DisplayName = "Person_3",
                        Date = new DateTime(2021, 8, 4),
                        Duration = 2,
                        Reason = "Project_3"
                    }
                }));
            HiBobParsed_MultipleFiles.AddParsedFile("file2.csv",
                new List<HiBobFileModel>(new HiBobFileModel[]
                {
                    new HiBobFileModel
                    {
                        DisplayName = "Person_2",
                        Date = new DateTime(2021, 3, 12),
                        Duration = 4,
                        Reason = "Project_2"
                    }
                }));
            HiBobParsed_MultipleFiles.AddParsedFile("file3.csv",
                new List<HiBobFileModel>(new HiBobFileModel[]
                {
                    new HiBobFileModel
                    {
                        DisplayName = "Person_4",
                        Date = new DateTime(2021, 5, 5),
                        Duration = 1,
                        Reason = "Project_4"
                    },
                    new HiBobFileModel
                    {
                        DisplayName = "Person_4",
                        Date = new DateTime(2021, 5, 6),
                        Duration = 2,
                        Reason = "Project_4"
                    }
                }));

            moqPeople = new Mock<IPeopleRepository>();
            moqProjects = new Mock<IProjectsRepository>();
            moqTimeReport = new Mock<ITimeReportsRepository>();
            moqReportedHours = new Mock<IReportedHoursRepository>();
           
            savingService = new HiBobFilesSavingService<HiBobFileModel>(moqPeople.Object, moqProjects.Object,
                moqTimeReport.Object, moqReportedHours.Object);
        }

        [Fact]
        public async Task SaveSingleFileSingleModel_AllOk()
        {
            int savedTimeReports = 1;
            
                
            moqPeople.Setup(repository => repository.GetByPersonNameAsync(It.IsAny<string>()))
                .ReturnsAsync(new PersonEntity(1, "Person_1", 2));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync(It.IsAny<string>()))
                .ReturnsAsync(new ProjectEntity(1, 1, "Project_1", DateTime.Now, 10, true, false));
            moqTimeReport.Setup(repository => repository.SaveCollectionAsync(It.IsAny<List<TimeReportEntity>>()))
                .ReturnsAsync(savedTimeReports);

            // Act
            var result = await savingService.SaveParsedAsync(HiBobParsed_SingleFile_SingleModel, AppUser);

            // Assert
            Assert.True(result.IsOperationOK);
            Assert.Equal(savedTimeReports, result.ProcessingOutput.TimeReportsSavedQuantity);
        }

        [Fact]
        public async Task SaveSingleFileMultipleModels_AllOk()
        {
            // Arrange
            int savedTimeReports = 1;
            
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_1"))
                .ReturnsAsync(new PersonEntity(1, "Person_1", 5));
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_2"))
                .ReturnsAsync(new PersonEntity(2, "Person_2", 5));
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_3"))
                .ReturnsAsync(new PersonEntity(3, "Person_3", 5));
            
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_1"))
                .ReturnsAsync(new ProjectEntity(1, 1, "Project_1", DateTime.Now, 10, true, false));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_2"))
                .ReturnsAsync(new ProjectEntity(2, 1, "Project_2", DateTime.Now, 10, true, false));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_3"))
                .ReturnsAsync(new ProjectEntity(3, 1, "Project_3", DateTime.Now, 10, true, false));
            
            moqTimeReport
                .Setup(repository => repository.SaveCollectionAsync(It.IsAny<List<TimeReportEntity>>()))
                .ReturnsAsync(savedTimeReports);

            // Act
            var result = await savingService.SaveParsedAsync(HiBobParsed_SingleFile_MultipleModels, AppUser);

            // Assert
            Assert.True(result.IsOperationOK);
            Assert.Equal(savedTimeReports, result.ProcessingOutput.TimeReportsSavedQuantity);
        }

        [Fact]
        public async Task SaveMultipleFiles_AllOk()
        {
            // Arrange
            int savedTimeReports = 3;
            
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_1"))
                .ReturnsAsync(new PersonEntity(1, "Person_1", 5));
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_2"))
                .ReturnsAsync(new PersonEntity(2, "Person_2", 5));
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_3"))
                .ReturnsAsync(new PersonEntity(3, "Person_3", 5));
            moqPeople.Setup(repository => repository.GetByPersonNameAsync("Person_4"))
                .ReturnsAsync(new PersonEntity(4, "Person_4", 5));
            
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_1"))
                .ReturnsAsync(new ProjectEntity(1, 1, "Project_1", DateTime.Now, 10, true, false));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_2"))
                .ReturnsAsync(new ProjectEntity(2, 1, "Project_2", DateTime.Now, 10, true, false));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_3"))
                .ReturnsAsync(new ProjectEntity(3, 1, "Project_3", DateTime.Now, 10, true, false));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync("Project_4"))
                .ReturnsAsync(new ProjectEntity(4, 1, "Project_4", DateTime.Now, 10, true, false));

            moqTimeReport.Setup(repository => repository.SaveCollectionAsync(It.IsAny<List<TimeReportEntity>>()))
                .ReturnsAsync(savedTimeReports);
            
            var result = await savingService.SaveParsedAsync(HiBobParsed_MultipleFiles, AppUser); 

            // Assert
            Assert.True(result.IsOperationOK);
            Assert.Equal(savedTimeReports, result.ProcessingOutput.TimeReportsSavedQuantity);
        }

        [Fact]
        public async Task TrySave_WrongPerson_Fail()
        {
            // Arrange
            int savedTimeReports = 0;

            moqPeople.Setup(repository => repository.GetByPersonNameAsync(It.IsAny<string>())).Throws(new Exception());
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync(It.IsAny<string>()))
                .ReturnsAsync(new ProjectEntity(1, 1, "project", DateTime.Now, 10, true, false));
            moqTimeReport.Setup(repository => repository.SaveCollectionAsync(It.IsAny<List<TimeReportEntity>>()))
                .ReturnsAsync(savedTimeReports);
            
            // Act
            var result = await savingService.SaveParsedAsync(HiBobParsed_SingleFile_MultipleModels, AppUser);

            // Assert
            Assert.False(result.IsOperationOK);
        }

        [Fact]
        public async Task TrySave_WrongProject_Fail()
        {
            // Arrange
            int savedTimeReports = 0;

            moqPeople.Setup(repository => repository.GetByPersonNameAsync(It.IsAny<string>()))
                .ReturnsAsync(new PersonEntity(1, "Person_1", 2));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync(It.IsAny<string>()))
                .Throws(new Exception());
            moqTimeReport.Setup(repository => repository.SaveCollectionAsync(It.IsAny<List<TimeReportEntity>>()))
                .ReturnsAsync(savedTimeReports);

            // Act
            var result = await savingService.SaveParsedAsync(HiBobParsed_SingleFile_SingleModel, AppUser);

            // Assert
            Assert.False(result.IsOperationOK);
        }

        [Fact]
        public async Task TrySave_WrongUser_Fail()
        {
            // Arrange
            int savedTimeReports = 0;

            moqPeople.Setup(repository => repository.GetByPersonNameAsync(It.IsAny<string>()))
                .ReturnsAsync(new PersonEntity(1, "person", 2, false));
            moqProjects.Setup(repository => repository.GetByAgreementTypeAsync(It.IsAny<string>()))
                .ReturnsAsync(new ProjectEntity(1, 1, "project", DateTime.Now, 10, true, false));
            moqTimeReport.Setup(repository => repository.SaveCollectionAsync(It.IsAny<List<TimeReportEntity>>()))
                .ReturnsAsync(savedTimeReports);

            // Act
            var result = await savingService.SaveParsedAsync(HiBobParsed_SingleFile_MultipleModels, AppUser);

            // Assert
            Assert.False(result.IsOperationOK);
        }
    }
}
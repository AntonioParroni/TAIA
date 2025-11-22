using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TAIA.Domain.Entities.BaseEntities;
using TAIA.Domain.IRepositories;
using TAIA.Domain.IServices;
using TAIA.Domain.Models.FileModels;
using TAIA.Domain.Models.Outputs;

namespace TAIA.App.Services
{
    public class HiBobFilesSavingService<TModel> : IParsedFilesSavingService<TModel> where TModel : HiBobFileModel
    {
        private readonly IPeopleRepository _peopleRepository;
        private readonly IProjectsRepository _projectsRepository;
        private readonly ITimeReportsRepository _timeReportsRepository;
        private readonly IReportedHoursRepository _reportedHoursRepository; // should we delete this useless repository from here ? 
        
        private readonly Dictionary<string, int> _personsIDs = new Dictionary<string, int>();
        private readonly Dictionary<string, int> _agreementsIDs = new Dictionary<string, int>();


        private const string FORMAT_TYPE = "HiBob";
        
        public HiBobFilesSavingService(IPeopleRepository peopleRepository, IProjectsRepository projectsRepository,
            ITimeReportsRepository timeReportsRepository, IReportedHoursRepository reportedHoursRepository)
        {
            _peopleRepository = peopleRepository;
            _projectsRepository = projectsRepository;
            _timeReportsRepository = timeReportsRepository;
            _reportedHoursRepository = reportedHoursRepository;
        }
        
        public async Task<OperationResult<TimeReportsResult>> SaveParsedAsync(
            ParsedFilesOutput<TModel> parsedModelsInFiles, AppUserEntity currentUser)
        {
            List<TimeReportEntity> parsedModelsDataToSave = new List<TimeReportEntity>();
    
            foreach (var parsedModelsInFile in parsedModelsInFiles.ParsedFiles)
            {
                List<ReportedHoursEntity> reportHoursToSave = new List<ReportedHoursEntity>();
    
                foreach (TModel parsedModel in parsedModelsInFile.parsedModels)
                {
                    int personId;
                    try
                    {
                        personId = GetCachedPersonId(parsedModel.DisplayName);
                    }
                    catch (Exception)
                    {
                        // VALIDATION ERROR 1: wrong person name detected (no such person in DB table "People")
                        return OperationResult<TimeReportsResult>.Error(
                            "Error on saving files. No such person in DB: '" + parsedModel.DisplayName + "'. File: " +
                            parsedModelsInFile.fileName);
                    }
                    
                    int projectId;
                    try
                    {
                        projectId = GetCachedAgreementId(parsedModel.Reason);
                    }
                    catch (Exception)
                    {
                        // VALIDATION ERROR 2: wrong project detected (no such project in DB table "Projects")
                        return OperationResult<TimeReportsResult>.Error(
                            "Error on saving files. No such project in DB: '" + parsedModel.Reason + "'. File: " +
                            parsedModelsInFile.fileName);
                    }

                    
                    // Creating our ReportHours and attaching it to our TimeReport
                    reportHoursToSave.Add(new ReportedHoursEntity(personId, projectId, parsedModel.Date,
                        parsedModel.Duration));
                }
                        // Creating our TimeReportEntity and attaching ReportedHours to it. And adding all of this into our collection
                parsedModelsDataToSave.Add(new TimeReportEntity(parsedModelsInFile.fileName, 
                                                                    FORMAT_TYPE, 
                                                                    DateTime.Now,
                                                                    currentUser.Login, 
                                                                    reportHoursToSave)); 
            }

            //batch saving with db transactions
    
            int savedTimeReports = await _timeReportsRepository.SaveCollectionAsync(parsedModelsDataToSave);
            if (savedTimeReports >= 1)
            {
                // VALIDATION OK
                return OperationResult<TimeReportsResult>.Ok("All data from files saved successfully", new TimeReportsResult(parsedModelsInFiles.ParsedFiles.Count, savedTimeReports));
            }
            else // VALIDATION ERROR
                return OperationResult<TimeReportsResult>.Error("Error on saving data..", new TimeReportsResult(parsedModelsInFiles.ParsedFiles.Count, savedTimeReports));
        }
        
        private int GetCachedPersonId(string personName)
        {
            if(_personsIDs.ContainsKey(personName))
            {
                return _personsIDs[personName];
            }
            else
            {
                int newPersonId = _peopleRepository.GetByPersonNameAsync(personName).Result.ID;
                _personsIDs.Add(personName, newPersonId);
                return newPersonId;
            }
        }
        
        private int GetCachedAgreementId(string agreementName)
        {
            if(_agreementsIDs.ContainsKey(agreementName))
            {
                return _agreementsIDs[agreementName];
            }
            else
            {
                int newAgreementId = _projectsRepository.GetByAgreementTypeAsync(agreementName).Result.ID;
                _agreementsIDs.Add(agreementName, newAgreementId);
                return newAgreementId;
            }
        }

    }
}
using System.ComponentModel.DataAnnotations;

namespace TAIA.Api.Models
{
    public class ProjectForPersonModel
    {
        public ProjectForPersonModel(int id, string agreementType)
        {
            ID = id;
            AgreementType = agreementType;
        }

        public int ID { get; set; }
        public string AgreementType { get; set; }
    }
}
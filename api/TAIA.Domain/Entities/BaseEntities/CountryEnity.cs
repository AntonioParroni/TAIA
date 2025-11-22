namespace TAIA.Domain.Entities.BaseEntities
{
    public class CountryEntity : BaseEntity
    {
        public string Country {get;set;}
        public string LocaleName {get;set;}
        public bool IsDeleted {get;set;}
        public CountryEntity(int id, string country, string localeName, bool isDeleted){
            base.ID = id;
            Country = country;
            LocaleName = localeName;
            IsDeleted = isDeleted;
        }
    }
}
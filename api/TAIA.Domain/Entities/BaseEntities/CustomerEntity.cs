using Dapper.Contrib.Extensions;

namespace TAIA.Domain.Entities.BaseEntities
{
    [Table("Customers")]
    public class CustomerEntity : BaseEntity
    {
        public CustomerEntity(int id, string customerName, string address, string phone, string bankName,
            string bankAddress1, string bankAddress2, string swift, string currency, int countryID, bool isDeleted = false)
        {
            ID = id;
            CustomerName = customerName;
            Address = address;
            Phone = phone;
            BankName = bankName;
            BankAddress1 = bankAddress1;
            BankAddress2 = bankAddress2;
            SWIFT = swift;
            Currency = currency;
            CountryID = countryID;
            IsDeleted = isDeleted;
        }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string BankName { get; set; }
        public string BankAddress1 { get; set; }
        public string BankAddress2 { get; set; }
        public string SWIFT { get; set; }
        public string Currency { get; set; }
        public int CountryID { get; set; }
        public bool IsDeleted {get;set;}
    }
}

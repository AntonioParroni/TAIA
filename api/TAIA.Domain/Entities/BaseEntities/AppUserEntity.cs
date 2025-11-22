namespace TAIA.Domain.Entities.BaseEntities
{
    public class AppUserEntity
    {
        public AppUserEntity(string login, string name)
        {
            Login = login;
            Name = name;
        }

        public string Login { get; set; } // Primary Key
        public string Name { get; set; }
    }
}

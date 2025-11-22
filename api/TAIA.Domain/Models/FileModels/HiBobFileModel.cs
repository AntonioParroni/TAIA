using System;

namespace TAIA.Domain.Models.FileModels
{
    public class HiBobFileModel : FileModel
    {
        public string DisplayName { get; set; }
        public DateTime Date { get; set; }
        public float Duration { get; set; }
        public string Reason { get; set; }
    }
}

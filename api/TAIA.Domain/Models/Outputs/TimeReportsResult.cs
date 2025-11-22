namespace TAIA.Domain.Models.Outputs
{
    public class TimeReportsResult : ProcessingOutput
    {
        public TimeReportsResult(int filesQuantity, int timeReportsQuantity)
        {
            FilesSavedQuantity = filesQuantity;
            TimeReportsSavedQuantity = timeReportsQuantity;
        }

        public int FilesSavedQuantity { get; set; }
        public int TimeReportsSavedQuantity { get; set; }
    }
}

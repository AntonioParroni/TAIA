namespace TAIA.Domain.Models.InfoModels
{
    public class InvoiceCustomerCounter
    {
        public string CustomerName { get; set; }
        public int Count { get; set; }
        
        public InvoiceCustomerCounter(string customerName, int count)
        {
            CustomerName = customerName;
            Count = count;
        }

        public InvoiceCustomerCounter()
        {
            
        }
    }
}
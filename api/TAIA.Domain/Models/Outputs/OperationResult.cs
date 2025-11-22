namespace TAIA.Domain.Models.Outputs
{
    public class OperationResult<TResult> where TResult : ProcessingOutput
    {
        public string ResultMessage { get; }
        public bool IsOperationOK { get; }
        public TResult ProcessingOutput { get; }

        private OperationResult(string msg, bool isOk, TResult output)
        {
            ResultMessage = msg;
            IsOperationOK = isOk;
            ProcessingOutput = output;
        }

        public static OperationResult<TResult> Ok(string msg = "Successful", TResult output = null)
        {
            return new OperationResult<TResult>(msg, true, output);
        }

        public static OperationResult<TResult> Error(string msg = "Error", TResult output = null)
        {
            return new OperationResult<TResult>(msg, false, output);
        }
    }
}

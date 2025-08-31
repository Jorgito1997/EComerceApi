namespace Application.MainModule.Common.Exceptions
{
    public class UnconfiguredServiceExecption: Exception
    {
        public UnconfiguredServiceExecption()
           : base()
        {
        }

        public UnconfiguredServiceExecption(string message)
            : base(message)
        {
        }
    }
}

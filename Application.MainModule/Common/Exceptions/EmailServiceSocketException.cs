namespace Application.MainModule.Common.Exceptions
{
    public class EmailServiceSocketException: Exception
    {
        public EmailServiceSocketException()
            : base()
        {

        }

        public EmailServiceSocketException(string message)
            : base(message)
        {

        }
    }
}

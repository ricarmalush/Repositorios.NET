namespace WebApiScheduleControl.Application.Exceptions
{
    public class ServerException : Exception
    {
        public ServerException(string message) : base(message) { }
    }
}

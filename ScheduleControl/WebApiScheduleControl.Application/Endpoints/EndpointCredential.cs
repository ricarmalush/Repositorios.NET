namespace WebApiScheduleControl.Application.Endpoints
{
    public abstract class EndpointCredential
    {
        public const string EndpointLogin = "Auth/Login?authType";
        public const string EndpointUserId = "User/UserByName?name=";
        public const string User = "User";
        public const string ProComById = "Communities/ProComById?";
    }
}

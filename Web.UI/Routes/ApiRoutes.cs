namespace Web.UI.Routes
{
    public static class ApiRoutes
    {
        // adjust base url for your API
        public const string Base = "http://localhost:5077/api";

        public static class Auth
        {
            public const string Login = Base + "/auth/login"; // implement server-side if needed
            public const string Register = Base + "/user/register";
            public const string Logout = $"{Base}/auth/logout";
        }

        public static class Projects
        {
            public const string BaseRoute = Base + "/project";
            public const string Get = BaseRoute + "/{id}";
            public const string List = BaseRoute;
        }

        public static class Tasks
        {
            public const string BaseRoute = Base + "/task";
            public const string Get = BaseRoute + "/{id}";
            public const string List = BaseRoute;
        }

        // add additional route groups as needed
        public const string Login = Auth.Login;
    }
}

namespace E_Commerce.Application.Common
{
    public record Error(string Code , string Description , ErrorType ErrorType = ErrorType.Failure)
    {
        public static Error Failure(string code = "Genral.Failure", string description = "General Failure Has Occured")
        {
            return new Error(code, description, ErrorType.Failure);
        }

        public static Error Validation(string code = "Genral.Validation", string description = "General Validation Error Has Occured")
        {
            return new Error(code, description, ErrorType.Validation);
        }

        public static Error NotFound(string code = "Genral.NotFound", string description = "Resource is NotFound")
        {
            return new Error(code, description, ErrorType.NotFound);
        }

        public static Error Conflict(string code = "Genral.Conflict", string description = "General Conflict Has Occured")
        {
            return new Error(code, description, ErrorType.Conflict);
        }

        public static Error Unauthorized(string code = "Genral.Unauthorized", string description = "Access is Denied Due to Rules")
        {
            return new Error(code, description, ErrorType.Unauthorized);
        }

        public static Error Forbidden(string code = "Genral.Forbidden", string description = "This Operation is Forbidden")
        {
            return new Error(code, description, ErrorType.Failure);
        }

        public static Error InvalidCredentials(string code = "Genral.InvalidCredentials", string description = "Provided Credentials is InValid")
        {
            return new Error(code, description, ErrorType.InvalidCredentials);
        }
    }

    public enum ErrorType
    {
        Failure =0,
        Validation =1,
        NotFound =2,
        Conflict=3,
        Unauthorized=4,
        Forbidden=5,
        InvalidCredentials=6
    }
}
using Domain.Common.Result;

namespace Domain.Common.Results
{
    public record struct Error
    {
        private string _code;
        private string _description;
        private ErrorType _type;

        public Error(string code, string description, ErrorType type)
        {
            _code = code;
            _description = description;
            _type = type;
        }

        public string Code { get => _code; }
        public string Description { get => _description; }
        public ErrorType Type { get => _type; }


        public static Error None() =>
           new(nameof(None), "No error.", ErrorType.None);

        public static Error Failure(string description = "An unexpected error occurred while processing the request.") =>
            new(nameof(Failure), description, ErrorType.Failure);

        public static Error Validation(string description = "One or more validation errors occurred.") =>
            new(nameof(Validation), description, ErrorType.Validation);

        public static Error NotFound(string description = "The requested resource was not found.") =>
            new(nameof(NotFound), description, ErrorType.NotFound);

        public static Error Conflict(string description = "A conflict occurred with the current state of the resource.") =>
            new(nameof(Conflict), description, ErrorType.Conflict);

        public static Error Unauthorized(string description = "Authentication is required to perform this action.") =>
            new(nameof(Unauthorized), description, ErrorType.Unauthorized);

        public static Error Forbidden(string description = "You do not have permission to perform this action.") =>
            new(nameof(Forbidden), description, ErrorType.Forbidden);

    }
}

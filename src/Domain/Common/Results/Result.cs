
namespace Domain.Common.Results
{
    public static class Result
    {
        public static Created Created => default;
        public static Removed Removed => default;
        public static Updated Updated => default;
        public static Successed Successed => default;
    }

    public class Result<TValue> : IResult
    {
        private TValue _value;
        private bool _success;
        private List<Error>? _errors = [];

        public Error? TopError => _errors?.First();
        public TValue Value { set; get; }
        public List<Error> Errors => _errors ?? [];
        public bool IsSuccess => _success;

        Result(Error? error)
        {
            ArgumentNullException.ThrowIfNull(error);

            _success = false;
            _errors.Add(error.Value);
        }
        Result(IEnumerable<Error>? errors)
        {
            if (errors is null || !errors.Any())
                throw new ArgumentNullException(nameof(errors));

            _success = false;
            _errors = errors.ToList(); ;
        }
        Result(TValue Value)
        {
            _success = true;
            _value = Value;
        }

        public static implicit operator Result<TValue>(TValue value)
            => new Result<TValue>(value);

        public static implicit operator Result<TValue>(Error? error)
            => new Result<TValue>(error);

        public static implicit operator Result<TValue>(List<Error>? errors)
            => new Result<TValue>(errors);

        public TNextValue Match<TNextValue>(
        Func<TValue, TNextValue> onSuccess,
        Func<List<Error>, TNextValue> onFailure)
        {
            ArgumentNullException.ThrowIfNull(onSuccess);
            ArgumentNullException.ThrowIfNull(onFailure);

            return _success
                ? onSuccess(_value)
                : onFailure(Errors);
        }
    }


    public record struct Created;
    public record struct Updated;
    public record struct Removed;
    public record struct Successed;

}

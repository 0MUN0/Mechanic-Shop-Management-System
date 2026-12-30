namespace Domain.Common.Results
{
    public interface IResult
    {
        public List<Error>? Errors { get; }
        public bool IsSuccess { get; }

    }
    public interface IResult<out Tvalue> : IResult
    {
        public Tvalue Value { get; }
    }
}

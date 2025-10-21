namespace mvp.Utilities.Results;

    public class Result
    {
        protected internal Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None)
            {
                throw new InvalidOperationException();
            }

            if (!isSuccess && error == Error.None)
            {
                throw new InvalidOperationException();
            }

            IsSuccess = isSuccess;
            Error = error;
        }

        protected internal Result(bool isSuccess, List<Error> errors)
        {
            if (isSuccess && errors.Any(e => e != Error.None))
            {
                throw new InvalidOperationException();
            }

            if (!isSuccess && !errors.Any())
            {
                throw new InvalidOperationException();
            }

            IsSuccess = isSuccess;
            Errors = errors;
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }
        public List<Error> Errors { get; }
        public static Result Success() => new Result(true, Error.None);
        public static Result Failure(Error error) => new Result(false, error);
        public static Result MultipleFailure(List<Error> errors) => new Result(false, errors);

        public static Result<T> Success<T>(T value)
        {
            return new Result<T>(value, true, Error.None);
        }

        public static Result<T> Failure<T>(Error error)
        {
            return new Result<T>(default, false, error);
        }

        public static Result<T> Create<T>(T? value)
        {
            return value is not null ? Success(value) : Failure<T>(Error.NullValue);
        }

        public static Result Failure(object roleUpdateFailed)
        {
            var errorMessage = roleUpdateFailed?.ToString() ?? "Unknown error";
            var error = Error.Failure("General.Failure", errorMessage);
            return new Result(false, error);
        }
    }

    public class Result<T> : Result
    {
        private readonly T? _value;
        protected internal Result(T? value, bool isSuccess, Error error) : base(isSuccess, error)
        {
            _value = value;
        }

        [NotNull]
        public T Value => IsSuccess ? _value! : throw new InvalidOperationException("The value of a failure result cannot be accessed!");

        public static implicit operator Result<T>(T? value) => Create(value);
    }


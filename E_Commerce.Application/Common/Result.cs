using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public class Result
    {

        public bool IsSuccess { get; }
        public IReadOnlyList<Error> Errors { get; }

        protected Result(bool isSuccess , IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors = errors;
        }

        public static Result Ok()
        {
            return new Result(true, Array.Empty<Error>());
        }
        public static Result Fail (Error error)
        {
            return new Result(false, new[] {error});
        }
        public static Result Fail(IReadOnlyList<Error> errors)
        {
            return new Result (false, errors);
        } 

    }

    public class Result<TValue> : Result
    {
        private readonly TValue _value;
        public TValue data => IsSuccess ? _value : throw new InvalidOperationException("Cannot Access The Value of Failed Result");

        public Result(TValue value) : base(true,Array.Empty<Error>()) 
        {
            _value = value;
        }

        private Result (Error error ) :base(false, new[] { error })
        {

        }

        private Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
        }

        public static Result<TValue> Ok (TValue value)
        {
            return new Result<TValue>(value);
        }
        public static Result<TValue> Fail (Error error)
        {
            return new Result<TValue> (error);
        }
        public static Result<TValue> Fail(IReadOnlyList<Error> errors)
        {
            return new Result<TValue>(errors);
        }

    }

}

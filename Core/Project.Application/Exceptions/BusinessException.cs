namespace Project.Application.Exceptions
{
    public class BusinessException : BaseException
    {
        public BusinessException(string message) : base(message) { }
    }
}

namespace SchoolAdmission.API.Exceptions;

public class AdmissionException : Exception
{
    public int StatusCode { get; }

    public AdmissionException(string message, int statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }
}

namespace EONIS.Api.Exceptions;

public abstract class AppException : Exception
{
    public abstract int StatusCode { get; }
    protected AppException(string poruka) : base(poruka) { }
}

//Traženi resurs nije pronađen (HTTP 404)
public class NotFoundException : AppException
{
    public override int StatusCode => StatusCodes.Status404NotFound;
    public NotFoundException(string poruka) : base(poruka) { }
}

//Nedovoljna količina na stanju (HTTP 400)
public class BusinessException : AppException
{
    public override int StatusCode => StatusCodes.Status400BadRequest;
    public BusinessException(string poruka) : base(poruka) { }
}

/// Konflikt  (HTTP 409).</summary>
public class ConflictException : AppException
{
    public override int StatusCode => StatusCodes.Status409Conflict;
    public ConflictException(string poruka) : base(poruka) { }
}

//Neautorizovan pristup (HTTP 401)
public class UnauthorizedAppException : AppException
{
    public override int StatusCode => StatusCodes.Status401Unauthorized;
    public UnauthorizedAppException(string poruka) : base(poruka) { }
}

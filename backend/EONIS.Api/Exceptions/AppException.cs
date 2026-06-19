namespace EONIS.Api.Exceptions;

/// <summary>Bazni izuzetak aplikacije sa pripadajućim HTTP status kodom.</summary>
public abstract class AppException : Exception
{
    public abstract int StatusCode { get; }
    protected AppException(string poruka) : base(poruka) { }
}

/// <summary>Traženi resurs nije pronađen (HTTP 404).</summary>
public class NotFoundException : AppException
{
    public override int StatusCode => StatusCodes.Status404NotFound;
    public NotFoundException(string poruka) : base(poruka) { }
}

/// <summary>Narušeno poslovno pravilo, npr. nedovoljna količina na stanju (HTTP 400).</summary>
public class BusinessException : AppException
{
    public override int StatusCode => StatusCodes.Status400BadRequest;
    public BusinessException(string poruka) : base(poruka) { }
}

/// <summary>Konflikt – npr. email već postoji (HTTP 409).</summary>
public class ConflictException : AppException
{
    public override int StatusCode => StatusCodes.Status409Conflict;
    public ConflictException(string poruka) : base(poruka) { }
}

/// <summary>Neispravni kredencijali / neautorizovan pristup (HTTP 401).</summary>
public class UnauthorizedAppException : AppException
{
    public override int StatusCode => StatusCodes.Status401Unauthorized;
    public UnauthorizedAppException(string poruka) : base(poruka) { }
}

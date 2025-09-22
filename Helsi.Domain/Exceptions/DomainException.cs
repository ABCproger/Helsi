namespace Helsi.Domain.Exceptions;

public class DomainException(string businessMessage) : Exception(businessMessage);
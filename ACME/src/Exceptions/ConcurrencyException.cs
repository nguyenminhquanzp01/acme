namespace ACME.Exceptions;

public class ConcurrencyException() : InvalidOperationException($"Object has been changed since loading");
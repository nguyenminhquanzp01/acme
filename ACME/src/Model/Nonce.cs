using ACME.Exceptions;

namespace ACME.Model;

public class Nonce(string token)
{
    public string Token { get; set; } = token;
}
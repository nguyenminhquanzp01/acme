using ACME.Model;

public interface IAuthorizationFactory
    {
        void CreateAuthorizations(Order order);
    }
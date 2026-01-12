using ACME.Model;

public interface IChallengeValidatorFactory
{
    IChallengeValidator GetValidator(Challenge challenge);
}
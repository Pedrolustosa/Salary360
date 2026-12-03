namespace Salary360.Application.Profile.Interfaces;

public interface IProfileIndicator
{
    string GetKey();

    ProfileIndicatorPiece Evaluate(ProfileIndicatorContext context);
}

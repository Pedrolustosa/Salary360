namespace Salary360.Application.Common.Exceptions;

public sealed class EmailDeliveryException()
    : Exception("The confirmation e-mail could not be sent.")
{
}

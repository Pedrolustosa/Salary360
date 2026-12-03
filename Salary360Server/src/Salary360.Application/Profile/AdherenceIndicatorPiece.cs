using Salary360.Application.Profile.Dtos;

namespace Salary360.Application.Profile;

public sealed record AdherenceIndicatorPiece(string Key, AdherenceDto Value) : ProfileIndicatorPiece(Key);

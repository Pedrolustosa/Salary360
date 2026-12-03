using Salary360.Application.Profile.Dtos;

namespace Salary360.Application.Profile;

public sealed record LevelIndicatorPiece(string Key, LevelIndicatorDto Value) : ProfileIndicatorPiece(Key);

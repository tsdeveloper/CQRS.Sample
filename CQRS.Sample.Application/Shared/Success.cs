namespace CQRS.Sample.Application.Shared;

public class Success
{
    public static readonly Success Instance = new();
    private Success() { }
}
namespace Shuttle.Specification;

public interface IAsyncSpecification<in T>
{
    Task<bool> IsSatisfiedByAsync(T candidate);
}
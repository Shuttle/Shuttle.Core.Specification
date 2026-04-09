namespace Shuttle.Specification;

public interface ISpecification<in T>
{
    bool IsSatisfiedBy(T candidate);
}
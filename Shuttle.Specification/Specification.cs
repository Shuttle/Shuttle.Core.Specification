using Shuttle.Contract;

namespace Shuttle.Specification;

public class Specification<T>(Func<T, bool> function) : ISpecification<T>
{
    public bool IsSatisfiedBy(T candidate)
    {
        return Guard.AgainstNull(function)(candidate);
    }
}
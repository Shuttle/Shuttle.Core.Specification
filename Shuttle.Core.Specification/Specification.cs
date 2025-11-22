using Shuttle.Core.Contract;

namespace Shuttle.Core.Specification;

public class Specification<T>(Func<T, bool> function) : ISpecification<T>
{
    public bool IsSatisfiedBy(T candidate)
    {
        return Guard.AgainstNull(function)(candidate);
    }
}
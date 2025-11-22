using Shuttle.Core.Contract;

namespace Shuttle.Core.Specification;

public class AsyncSpecification<T>(Func<T, Task<bool>> function) : IAsyncSpecification<T>
{
    public async Task<bool> IsSatisfiedByAsync(T candidate)
    {
        return await Guard.AgainstNull(function).Invoke(candidate);
    }
}
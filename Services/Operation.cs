namespace DiLifetimesDemo.Services
{
    public class Operation : IOperation
    {
        public Guid OperationId { get; } = Guid.NewGuid();
    }

    // Marker interfaces to distinguish lifetimes
    public interface IOperationTransient : IOperation { }
    public interface IOperationScoped : IOperation { }
    public interface IOperationSingleton : IOperation { }

    public class OperationTransient : Operation, IOperationTransient { }
    public class OperationScoped : Operation, IOperationScoped { }
    public class OperationSingleton : Operation, IOperationSingleton { }
}

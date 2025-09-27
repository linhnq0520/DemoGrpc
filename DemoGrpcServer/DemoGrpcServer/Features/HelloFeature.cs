using LinKit.Core.Cqrs;
using LinKit.Grpc;

namespace DemoGrpcServer.Features
{
    [GrpcEndpoint(typeof(Greeter.GreeterBase), "SayHello")]
    public class HelloQuery : ICommand<HelloResponse>
    {
        public string Name { get; set; }
    }

    public class HelloResponse
    {
        public string Message { get; set; }
    }

    [CqrsHandler]
    public class HelloQueryHandler : ICommandHandler<HelloQuery, HelloResponse>
    {
        public Task<HelloResponse> HandleAsync(HelloQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new HelloResponse
            {
                Message = "Hello " + query.Name
            });
        }
    }
}

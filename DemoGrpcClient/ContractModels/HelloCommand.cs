using DemoGrpcServer;
using LinKit.Core.Cqrs;
using LinKit.Grpc;

namespace DemoGrpcClient.ContractModels
{
    [GrpcClient(typeof(Greeter.GreeterClient), "SayHelloAsync")]
    public class HelloCommand : ICommand<HelloResponse>
    {
        public string Name { get; set; }
    }

    public class HelloResponse
    {
        public string Message { get; set; }
    }
}

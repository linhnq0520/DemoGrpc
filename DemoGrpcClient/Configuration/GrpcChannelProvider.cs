using Grpc.Core;
using Grpc.Net.Client;
using LinKit.Grpc;

namespace DemoGrpcClient.Configuration
{
    public class GrpcChannelProvider : IGrpcChannelProvider
    {
        public GrpcChannel GetChannelFor<TClient>() where TClient : ClientBase
        {
            return GrpcChannel.ForAddress("https://localhost:7162");
        }
    }
}

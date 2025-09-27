using DemoGrpcClient.ContractModels;
using LinKit.Grpc;
using Microsoft.AspNetCore.Mvc;

namespace DemoGrpcClient.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IServiceProvider _serviceProvider;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }


        [HttpPost]
        public async Task<IActionResult> Hello(string name, string port)
        {
            //Grpc.Net.Client.GrpcChannel channel = Grpc.Net.Client.GrpcChannel.ForAddress($"http://localhost:{port}");
            //DemoGrpcServer.Greeter.GreeterClient client = new DemoGrpcServer.Greeter.GreeterClient(channel);
            //DemoGrpcServer.HelloReply reply = await client.SayHelloAsync(new DemoGrpcServer.HelloRequest { Name = name });
            IGrpcMediator mediator = _serviceProvider.GetRequiredService<IGrpcMediator>();
            HelloCommand command = new HelloCommand()
            {
                Name = name
            };
            HelloResponse repsone = await mediator.QueryAsync<HelloCommand, HelloResponse>(command);

            return Ok(repsone.Message);
        }

    }
}

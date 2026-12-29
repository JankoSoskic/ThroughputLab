
using NBomber.Contracts;
using NBomber.CSharp;
using System.Net.Http;

using var httpClient = new HttpClient
{
    Timeout = TimeSpan.FromSeconds(10)
};

var bidCapture = CreateWeatherScenario(
    "BidCapture",
    "http://localhost:5001/weatherforecast");

var bidTracking = CreateWeatherScenario(
    "BidTracking",
    "http://localhost:5002/weatherforecast");

var bidProducer = CreateWeatherScenario(
    "BidProducer",
    "http://localhost:5003/weatherforecast");
NBomberRunner
    .RegisterScenarios(
        bidCapture,
        bidTracking,
        bidProducer)
    .Run();

ScenarioProps CreateWeatherScenario(string name, string url)
{
    return Scenario.Create(name, async context =>
    {
        try
        {
            using var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return Response.Fail(
                    statusCode: ((int)response.StatusCode).ToString());

            return Response.Ok();
        }
        catch (Exception ex)
        {
            return Response.Fail(
                statusCode: "Exception",
                message: ex.Message
            );
        }
    })
    .WithoutWarmUp()
    .WithLoadSimulations(
        Simulation.Inject(
            rate: 2,
            interval: TimeSpan.FromSeconds(1),
            during: TimeSpan.FromSeconds(30)
        )
    );
}

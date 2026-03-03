using System.Text.Json;
using MQTTnet;
using IotBackend.Domain.Entities;
using IotBackend.Application.Services;

namespace IotBackend.Infrastructure.Mqtt;

public class MqttWorker(
    ILogger<MqttWorker> logger,
    IConfiguration configuration,
    IServiceScopeFactory scopeFactory)
    : BackgroundService
{
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = configuration["Mqtt:Host"] ?? "localhost";
        var port = configuration.GetValue<int>("Mqtt:Port", 1883);
        var username = configuration["Mqtt:Username"] ?? "";
        var password = configuration["Mqtt:Password"] ?? "";
        var topic = configuration["Mqtt:Topic"] ?? "esp32/sensor/#";
        var reconnectDelay = configuration.GetValue<int>("Mqtt:ReconnectDelaySec", 5);

        var mqttFactory = new MqttClientFactory();
        using var mqttClient = mqttFactory.CreateMqttClient();
    
        mqttClient.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                var payload = e.ApplicationMessage.ConvertPayloadToString();
                
                Console.WriteLine("payload: " + payload);
                
                // var data = JsonSerializer.Deserialize<SensorData>(payload, new JsonSerializerOptions
                // {
                //     PropertyNameCaseInsensitive = true
                // });
                //
                // if (data is null)
                // {
                //     logger.LogWarning("Invalid JSON received.");
                //     return;
                // }
                //
                // Console.WriteLine(data.AirQuality);
                // return;

                // using var scope = scopeFactory.CreateScope();
                // var service = scope.ServiceProvider.GetRequiredService<SensorService>();
                //
                // await service.SaveAsync(data, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing MQTT message.");
            }
        };

        mqttClient.DisconnectedAsync += async e =>
        {
            logger.LogWarning("MQTT disconnected. Reconnecting in {Delay}s...", reconnectDelay);
            await Task.Delay(TimeSpan.FromSeconds(reconnectDelay), stoppingToken);

            try
            {
                await mqttClient.ConnectAsync(BuildOptions(configuration), CancellationToken.None);
                logger.LogInformation("Reconnected to MQTT.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Reconnect failed.");
            }
        };

        await ConnectWithRetry(mqttClient, host, port, stoppingToken);

        var topicFilter = mqttFactory.CreateTopicFilterBuilder().WithTopic(topic).WithAtLeastOnceQoS();
        var mqttSubscribeOptions = mqttFactory.CreateSubscribeOptionsBuilder().WithTopicFilter(topicFilter).Build();

        await mqttClient.SubscribeAsync(mqttSubscribeOptions, stoppingToken);
        logger.LogInformation("Subscribed to {Topic}", topic);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ConnectWithRetry(IMqttClient mqttClient, string host, int port, CancellationToken token)
    {
        const int maxRetry = 5;
        const int delaySeconds = 3;

        for (int attempt = 1; attempt <= maxRetry; attempt++)
        {
            try
            {
                await mqttClient.ConnectAsync(BuildOptions(configuration), token);
                logger.LogInformation("Connected to MQTT.");
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Connect attempt {Attempt} failed.", attempt);

                if (attempt == maxRetry)
                    throw;

                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), token);
            }
        }
    }

    private static MqttClientOptions BuildOptions(IConfiguration configuration)
    {
        var host = configuration["Mqtt:Host"] ?? "localhost";
        var port = configuration.GetValue<int>("Mqtt:Port", 1883);
        var username = configuration["Mqtt:Username"] ?? "";
        var password = configuration["Mqtt:Password"] ?? "";
        
        return new MqttClientOptionsBuilder()
            .WithTcpServer(host, port)
            .WithCredentials(username, password)
            .WithClientId("iot-backend")
            .Build();
    }
}
# EventGrid Simulator

A standalone Azure EventGrid simulator for local development. This tool allows you to develop and test Azure EventGrid-based applications locally without connecting to Azure.

## Features

- **EventGrid-Compatible API**: Publish events using the standard `Azure.Messaging.EventGrid` SDK
- **Web UI**: Manage topics, subscriptions, and monitor events through an intuitive Blazor UI
- **Event Type Filtering**: Filter events by event type (just like Azure EventGrid subscriptions)
- **Azurite Integration**: Delivers events to local Azure Storage Queues via Azurite
- **Auto Queue Creation**: Automatically creates queues if they don't exist
- **File-Based Configuration**: Persistent configuration across restarts
- **Docker Support**: Easy deployment with Docker Compose

## Quick Start

### Using Docker Compose (Recommended)

1. **Start the simulator**:
   ```bash
   docker-compose up -d
   ```

2. **Access the Web UI**:
   - Open [http://localhost:5000](http://localhost:5000) in your browser
   - Create topics and subscriptions through the UI

3. **Access API Documentation**:
   - Swagger UI available at [http://localhost:5000/swagger](http://localhost:5000/swagger)

### Using .NET CLI

1. **Prerequisites**:
   - .NET 10 SDK installed
   - Azurite installed and running

2. **Start Azurite**:
   ```bash
   azurite --queueHost 127.0.0.1
   ```

3. **Run the simulator**:
   ```bash
   cd src/EventGrid.Simulator.Web
   dotnet run
   ```

4. **Access the application**:
   - Web UI: [http://localhost:5000](http://localhost:5000)
   - Swagger: [http://localhost:5000/swagger](http://localhost:5000/swagger)

## Configuration

### Environment Variables

- `ConfigFilePath`: Path to configuration file (default: `data/simulator-config.json`)
- `AzuriteConnectionString`: Azurite connection string (default: `UseDevelopmentStorage=true`)
- `AutoCreateQueues`: Automatically create queues (default: `true`)

### Example Configuration

```bash
# Docker
docker run -p 5000:8080 \
  -e ConfigFilePath=/app/data/config.json \
  -e AzuriteConnectionString="UseDevelopmentStorage=true" \
  -e AutoCreateQueues=true \
  eventgrid-simulator
```

## Using with Your Services

### 1. Configure Your Service

Update your service's `appsettings.Development.json`:

```json
{
  "ChangeFeedBroadcastServiceOptions": {
    "DomainEndpoint": "http://localhost:5000",
    "AllEventsTopicName": "all-events"
  },
  "AzureWebJobsStorage": "UseDevelopmentStorage=true"
}
```

### 2. Update Authentication (for local development)

Modify your service's `Program.cs` to use simple authentication for local development:

```csharp
var credential = builder.Environment.IsDevelopment()
    ? new AzureKeyCredential("local-dev-key") // Local simulator (no auth required)
    : new DefaultAzureCredential();            // Azure production

var client = new EventGridPublisherClient(
    new Uri(domainEndpoint),
    credential);
```

### 3. Create Topics and Subscriptions via UI

1. Open [http://localhost:5000](http://localhost:5000)
2. Navigate to **Topics** → Create a topic (e.g., `/topics/all-events`)
3. Navigate to **Subscriptions** → Create subscriptions:
   - **Topic**: Select your topic
   - **Queue Name**: Name of the queue (e.g., `inputpackagehandler`)
   - **Event Type Filters**: Comma-separated event types (e.g., `SigningRequestReceivedEvent, InputPackageCreatedEvent`)

### 4. Test Your Service

Your service can now publish events to the simulator, which will route them to Azurite queues. Your Azure Functions will trigger from those queues.

## API Endpoints

### EventGrid-Compatible Publishing API

```http
POST /topics/{topicName}/api/events
Content-Type: application/json

[
  {
    "id": "unique-id",
    "eventType": "Order.Created",
    "subject": "Order.Created",
    "eventTime": "2026-01-20T10:00:00Z",
    "data": { "orderId": 123 },
    "dataVersion": "1.0"
  }
]
```

### Admin APIs

#### Topics
- `GET /api/topics` - List all topics
- `POST /api/topics` - Create a topic
- `GET /api/topics/{id}` - Get topic details
- `PUT /api/topics/{id}` - Update a topic
- `DELETE /api/topics/{id}` - Delete a topic

#### Subscriptions
- `GET /api/subscriptions` - List all subscriptions
- `POST /api/subscriptions` - Create a subscription
- `GET /api/subscriptions/{id}` - Get subscription details
- `PUT /api/subscriptions/{id}` - Update a subscription
- `DELETE /api/subscriptions/{id}` - Delete a subscription

## Example: Publishing Events from Code

```csharp
using Azure;
using Azure.Messaging.EventGrid;

var client = new EventGridPublisherClient(
    new Uri("http://localhost:5000/topics/all-events"),
    new AzureKeyCredential("local-dev-key"));

var evt = new EventGridEvent(
    subject: "Order.Created",
    eventType: "Order.Created",
    dataVersion: "1.0",
    data: new { OrderId = 123, Total = 99.99 });

await client.SendEventAsync(evt);
```

## Example: Consuming Events from Azurite Queue

Your Azure Function will work without changes:

```csharp
[FunctionName("OrderProcessor")]
public async Task Run(
    [QueueTrigger("orders-queue", Connection = "AzureWebJobsStorage")]
    string message,
    ILogger log)
{
    // Message will contain the EventGrid envelope with your event
    log.LogInformation($"Processing order: {message}");
}
```

## Architecture

```
Your Service → EventGrid Simulator → Azurite Queue → Azure Function
```

1. **Your Service**: Publishes events using `EventGridPublisherClient`
2. **EventGrid Simulator**:
   - Receives events via REST API
   - Matches events to subscriptions based on event type filters
   - Delivers events to Azurite queues
3. **Azurite**: Local Azure Storage emulator with queue support
4. **Azure Function**: Triggers from queue, processes events

## Configuration File Format

The simulator stores configuration in `data/simulator-config.json`:

```json
{
  "topics": [
    {
      "id": "guid",
      "name": "/topics/all-events",
      "displayName": "All Events Topic",
      "createdAt": "2026-01-20T10:00:00Z"
    }
  ],
  "subscriptions": [
    {
      "id": "guid",
      "name": "Order Events",
      "topicId": "topic-guid",
      "queueName": "orders-queue",
      "eventTypeFilters": ["Order.Created", "Order.Updated"],
      "enabled": true,
      "createdAt": "2026-01-20T10:00:00Z"
    }
  ],
  "settings": {
    "azuriteConnectionString": "UseDevelopmentStorage=true",
    "maxEventHistory": 1000,
    "autoCreateQueues": true,
    "maxRetries": 3,
    "initialRetryDelaySeconds": 1
  }
}
```

## Troubleshooting

### Events not appearing in queues

1. Check that Azurite is running: `http://localhost:10001/devstoreaccount1`
2. Verify topic exists in simulator UI
3. Verify subscription exists and is **enabled**
4. Check event type filters match your event's `eventType` property
5. Check simulator logs for delivery errors

### Azure Function not triggering

1. Ensure `AzureWebJobsStorage` is set to `UseDevelopmentStorage=true`
2. Verify queue name in subscription matches your QueueTrigger
3. Check Azurite is accessible from your function app
4. Use Azure Storage Explorer to manually inspect queues

### Cannot access Web UI

1. Check that port 5000 is not in use
2. Try `http://localhost:5000` instead of `https://`
3. Check Docker container logs: `docker logs eventgrid-simulator`

## Development

### Build from Source

```bash
# Clone or navigate to the repository
cd eventgrid-local

# Restore dependencies
dotnet restore

# Build
dotnet build

# Run
dotnet run --project src/EventGrid.Simulator.Web
```

### Run Tests

```bash
dotnet test
```

## Project Structure

```
eventgrid-local/
├── src/
│   ├── EventGrid.Simulator.Web/       # Blazor UI + API
│   ├── EventGrid.Simulator.Core/      # Core services and models
│   └── EventGrid.Simulator.Storage/   # File-based configuration storage
├── tests/
│   └── EventGrid.Simulator.Tests/     # Unit and integration tests
├── docker-compose.yml                  # Docker Compose configuration
├── Dockerfile                          # Docker image definition
└── README.md                           # This file
```

## License

This project is provided as-is for local development purposes.

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

## Roadmap

- [ ] Webhook delivery support
- [ ] Advanced filtering (subject patterns, data filters)
- [ ] CloudEvents schema support
- [ ] Dead letter queue simulation
- [ ] Event history viewer in UI
- [ ] Metrics and monitoring dashboard
- [ ] Event replay functionality

---

Built with ❤️ for local Azure EventGrid development

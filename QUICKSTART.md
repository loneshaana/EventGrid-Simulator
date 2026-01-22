# Quick Start Guide

## Running the EventGrid Simulator

### Option 1: Docker Compose (Easiest)

1. **Start everything**:
   ```bash
   docker-compose up -d
   ```

2. **Access the Web UI**:
   - Open http://localhost:5000 in your browser

3. **Stop the simulator**:
   ```bash
   docker-compose down
   ```

### Option 2: .NET CLI (For Development)

1. **Start Azurite** (in a separate terminal):
   ```bash
   azurite --queueHost 127.0.0.1
   ```

2. **Run the simulator** (in another terminal):
   ```bash
   cd src/EventGrid.Simulator.Web
   dotnet run
   ```

3. **Access the Web UI**:
   - Open http://localhost:5000

## Setting Up Your First Topic and Subscription

1. **Open the Web UI**: http://localhost:5000

2. **Create a Topic**:
   - Click **Topics** in the sidebar
   - Click **Create Topic**
   - Enter:
     - **Topic Name**: `all-events` (will become `/topics/all-events`)
     - **Display Name**: `All Events Topic`
   - Click **Save**

3. **Create a Subscription**:
   - Click **Subscriptions** in the sidebar
   - Click **Create Subscription**
   - Enter:
     - **Subscription Name**: `My First Subscription`
     - **Topic**: Select `all-events`
     - **Queue Name**: `test-queue`
     - **Event Type Filters**: `Order.Created, Order.Updated`
     - **Enabled**: Toggle ON
   - Click **Save**

## Testing Event Publishing

### Using curl:

```bash
curl -X POST http://localhost:5000/topics/all-events/api/events \
  -H "Content-Type: application/json" \
  -d '[{
    "id": "test-1",
    "eventType": "Order.Created",
    "subject": "Order.Created",
    "eventTime": "2026-01-20T10:00:00Z",
    "data": {"orderId": 123, "total": 99.99},
    "dataVersion": "1.0"
  }]'
```

### Using .NET Code:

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
Console.WriteLine("Event published!");
```

## Verifying Events in Azurite

1. **Install Azure Storage Explorer** (optional):
   - Download from https://azure.microsoft.com/en-us/products/storage/storage-explorer/

2. **Connect to local Azurite**:
   - Connection String: `UseDevelopmentStorage=true`

3. **Check queues**:
   - Navigate to Storage Accounts → (Local and Attached) → Storage Accounts → Queues
   - You should see `test-queue` with your event

## Integrating with Your Service

### Step 1: Update appsettings.Development.json

```json
{
  "EventGrid": {
    "DomainEndpoint": "http://localhost:5000/topics/all-events",
    "TopicName": "all-events"
  },
  "AzureWebJobsStorage": "UseDevelopmentStorage=true"
}
```

### Step 2: Modify Authentication (for local dev)

```csharp
// In your Program.cs or Startup.cs
var endpoint = configuration["EventGrid:DomainEndpoint"];
var credential = hostEnvironment.IsDevelopment()
    ? new AzureKeyCredential("local-dev-key") // Local
    : new DefaultAzureCredential();            // Production

var eventGridClient = new EventGridPublisherClient(
    new Uri(endpoint),
    credential);
```

### Step 3: Run Your Service Locally

Your service will now publish events to the local simulator!

## Next Steps

- Explore the **Dashboard** to see stats
- Use **Swagger UI** at http://localhost:5000/swagger to test APIs
- Configure event type filters to route different events to different queues
- Set up Azure Functions to consume from Azurite queues

## Common Issues

### Port 5000 already in use
Change the port in `docker-compose.yml`:
```yaml
ports:
  - "5001:8080"  # Use port 5001 instead
```

### Events not appearing in queues
1. Check that Azurite is running
2. Verify subscription is **Enabled**
3. Check event type matches the filter

### Azure Function not triggering
1. Ensure `AzureWebJobsStorage` is `UseDevelopmentStorage=true`
2. Verify queue name matches your `[QueueTrigger]` attribute
3. Make sure Azurite is running

---

For more details, see the full [README.md](README.md)

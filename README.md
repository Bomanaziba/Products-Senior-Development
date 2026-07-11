# Products Service

.NET 8 Products Web API with API-key secured product endpoints, JSON file persistence, unit tests, integration tests, and a React frontend.

## Requirements Coverage

- Anonymous `GET /health` endpoint.
- Secured product endpoints using API-key authentication.
- `POST /api/products` creates a product.
- `GET /api/products` returns all products as JSON.
- `GET /api/products/colour/{colour}` returns products for a specific colour.
- Unit tests cover domain and application behavior.
- Integration tests cover health, authentication, create/list/filter, validation, and duplicate SKU responses.
- React frontend consumes the API.
- Architecture diagram shows how this service fits into an event-driven microservices architecture.

## Run the API

```bash
dotnet run --project src/Products.Api/Products.Api.csproj --launch-profile http
```

The default local URL is `http://localhost:5080`.

Default development API key:

```text
local-dev-api-key
```

## Run Tests

```bash
dotnet test ProductsService.slnx --nologo --verbosity minimal
```

## Run the Frontend

```bash
cd frontend/products-web
npm install
npm run dev
```

The frontend defaults to `http://localhost:5173` and calls the API at `http://localhost:5080`.

## Architecture

```mermaid
flowchart LR
    user[User] --> web[React Products UI]
    web -->|HTTPS + API key| productsApi[Products API]

    productsApi --> app[Application Layer]
    app --> domain[Domain Model]
    app --> repo[(Product Store)]
    app --> events[ProductCreated Event]

    events --> broker[(Message Broker)]
    broker --> orders[Orders Service]
    broker --> search[Search/Read Model]
    orders --> payments[Payments Service]
    payments --> broker
    broker --> notifications[Notifications Service]

    productsApi --> observability[Logs / Metrics / Traces]
    orders --> observability
    payments --> observability
```

The current implementation uses JSON file storage and a no-op event publisher for local simplicity. In production, `IProductRepository` can be replaced with a database-backed implementation and `IProductEventPublisher` can publish to Kafka, RabbitMQ, SNS/SQS, Azure Service Bus, or another broker without changing API controllers or domain logic.
# Products-Senior-Development

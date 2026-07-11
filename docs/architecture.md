# Products Service Architecture

```mermaid
flowchart TB
    subgraph Client
        ui[React Products UI]
    end

    subgraph ProductsService[Products Service]
        api[Products Web API]
        auth[API Key Authentication]
        application[Application Services]
        domain[Product Domain Model]
        storage[(Product Store)]
        publisher[Product Event Publisher]
    end

    subgraph Platform
        broker[(Event Broker)]
        logs[Observability]
    end

    subgraph DownstreamServices[Other Services]
        orders[Orders Service]
        payments[Payments Service]
        inventory[Inventory Service]
        notifications[Notifications Service]
        reporting[Reporting / Search Projection]
    end

    ui -->|REST JSON| api
    api --> auth
    api --> application
    application --> domain
    application --> storage
    application --> publisher
    publisher -->|ProductCreated| broker

    broker --> orders
    broker --> inventory
    broker --> reporting
    orders --> payments
    payments -->|PaymentCompleted / PaymentFailed| broker
    broker --> notifications

    api --> logs
    orders --> logs
    payments --> logs
    inventory --> logs
```

## Notes

- The API owns product creation and read endpoints.
- The domain layer enforces product invariants such as price, colour, SKU, and text normalization.
- The application layer coordinates validation, persistence, duplicate SKU checks, and event publishing.
- Product events let other services react without synchronous coupling to the Products API.
- The local implementation uses file storage and a no-op publisher; those are infrastructure details behind interfaces.

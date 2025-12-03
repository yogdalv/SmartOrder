# SmartOrder

# SmartOrderPlatform – .NET 8 Microservices System

This is a production-like microservices architecture built with:

✔ Order, Inventory, Notification microservices  
✔ RabbitMQ event-driven communication  
✔ API Gateway (Ocelot)  
✔ SQL Server + EF Core  
✔ Clean Architecture + CQRS  
✔ Serilog + Seq centralized logging  
✔ Docker Compose for orchestration  

## Architecture

                   [Client / UI / Postman]
                             |
                         [API Gateway]
                             |
        ------------------------------------------------
        |                     |                        |
    [Order Service]     [Inventory Service]     [Notification Service]
        |                     |                        |
    SQL Server             SQL Server                RabbitMQ
        |                     |                        |
        ----------------------|-------------------------
                             |
                         [Seq Logging]


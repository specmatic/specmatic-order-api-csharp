# .NET Order API

An ASP.NET Core service that manages products and orders for a small ecommerce application. Its API is described by [specs/api_order_v3.yaml](specs/api_order_v3.yaml).

![Website UI calls the BFF, which calls this API](architecture.svg)

## Run

Requires the .NET 9 SDK.

```shell
cd order-api-csharp
dotnet run
```

The service listens on port 8090.

## Test

The tests start the service in a container, so Docker must be running. From the repository root, run:

```shell
dotnet test
```

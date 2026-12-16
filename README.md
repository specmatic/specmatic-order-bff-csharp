# .NET Order BFF

An ASP.NET Core BFF (Backend for Frontend). It serves a product and order API to frontend clients and calls the Order API over HTTP.

## Specifications

* [BFF API](specs/product_search_bff_v4.yaml): the OpenAPI spec for this service.
* [Order API](specs/api_order_v3.yaml): the OpenAPI spec for the service this BFF calls.

## Run

Requires the .NET 9 SDK and a running Order API.

```shell
cd order-bff-csharp
dotnet run
```

The service listens on port 8080. Set the Order API's address with `ORDER_API_URL` in [launchSettings.json](order-bff-csharp/Properties/launchSettings.json). The default is `http://localhost:8090`.

## Test

From the repository root, run:

```shell
dotnet test
```

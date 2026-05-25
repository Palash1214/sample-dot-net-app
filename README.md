# Sample .NET Docker Project

## Run Locally
```bash
dotnet restore
dotnet run
```

## Build Docker Image
```bash
docker build -t dotnet-sample-app .
```

## Run Docker Container
```bash
docker run -d -p 8080:8080 --name dotnet-container dotnet-sample-app
```

## Test Application
Open:
http://localhost:8080

Health endpoint:
http://localhost:8080/health

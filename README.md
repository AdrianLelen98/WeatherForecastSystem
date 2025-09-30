# Weather Forecast API

## 📌 Project Description
A .NET Core microservice that provides weather forecasts based on data from **at least three external sources**.  
Developed as part of a recruitment assignment.  

## ⚙️ Features
- Retrieve weather forecast for a selected city.  
- Aggregate data from multiple external weather APIs.  
- **Caching mechanism** to reduce the number of external requests.  
- Expose data via a **REST API**.  
- **Dockerfile** for containerization.  
- Deployment on **Azure** (free tier).  
- **Postman collection** for testing.  

## 🛠️ Tech Stack
- .NET Core (C#)  
- ASP.NET Core Web API  
- Caching (MemoryCache)  
- Docker  
- Azure App Service (deployment)  
- Postman (testing collection)  

## 🚀 Run Locally
1. Clone the repository:  
   ```bash
   git clone https://github.com/AdrianLelen98/WeatherForecastSystem.git
   cd WeatherForecastSystem/src/WeatherApi
2. Run the application
   ```bash
   dotnet run

## 🐳 Run with Docker
1. Clone the repository:  
   ```bash
   git clone https://github.com/AdrianLelen98/WeatherForecastSystem.git
   cd WeatherForecastSystem/src/WeatherApi

2. Build the image:
   ```bash
   docker build -t weather-api .

3. Run the container:
   ```bash
   docker run -p 8080:80 weather-api


## ☁️ Azure Deployment
The application is deployed on Azure App Service (free tier).

## 📂 Postman Collection
Test collection available in the repository: Weather Forecast.postman_collection.json
Includes sample requests with parameters.


## ⚠️ Limitations

- Forecast range varies per provider

| Provider        | Free plan forecast range | Notes |
|-----------------|--------------------------|-------|
| OpenWeatherMap  | 5 days (3-hour intervals) | Daily/hourly forecasts unavailable on free tier |
| WeatherAPI      | 3 days                   | Up to 14 days available on paid plans |
| Visual Crossing | 15 days                  | Full access even on free mode |

- Data consistency – different providers may return slightly different temperature, humidity, or condition values for the same location and time.
- Free tier limitations – usage may be restricted by request quotas or reduced accuracy depending on provider plans.
- Latency – since data is aggregated from multiple sources, response time depends on their availability.

## 🔮 Future Improvements

- Add more external weather providers
- Implement failover mechanism for unavailable APIs
- Add authentication and request rate limiting
- Persisted caching (e.g., Azure Cache for Redis)
- Add CI/CD pipeline (GitHub Actions / Azure DevOps)

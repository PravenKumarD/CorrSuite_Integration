# Dockerfile for building and running the API application

# The build stage is based on the .NET SDK image, which is used to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env

# Set the working directory to /App
WORKDIR /App

# Copy everything from the current directory to the /App directory in the container
COPY . ./

# Restore all the project dependencies as distinct layers
RUN dotnet restore

# Build and publish the application in Release mode, outputting the result to the /out directory
RUN dotnet publish -c Release -o out

# The runtime stage is based on the .NET ASP.NET image, which is used to run the application
FROM mcr.microsoft.com/dotnet/aspnet:8.0

ARG TAG_NAME=v12.1.5
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Expose port 5020 for HTTP traffic
EXPOSE 5040

# Set the HTTP_PORTS environment variable to 5020
ENV HTTP_PORTS=5040
ENV CORR_APP_VERSION=${TAG_NAME}

# Set the working directory to /App
WORKDIR /App

# Copy the built application from the build-env stage to the /App directory in the runtime stage
COPY --from=build-env /App/out .
COPY --from=build-env /App/out/appsettings.prod.json ./appsettings.json

# Set the entrypoint command to run the application using the dotnet command and the api.dll file
ENTRYPOINT ["dotnet", "api.dll"]

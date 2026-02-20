#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
FROM mcr.microsoft.com/dotnet/sdk:6.0
WORKDIR /home
RUN apt update
RUN git clone https://DevOpsDilip:ATBBBhAr8EupvXfF4dB34W2ggAAU4172D3DD@bitbucket.org/vglglobal/ams-schedular.git
WORKDIR /home/ams-schedular/src/Schedular.API
RUN pwd
RUN ls -al
RUN dotnet restore Schedular.API.csproj

RUN dotnet publish Schedular.API.csproj -c Release -o /home/app

WORKDIR /home/app
ENTRYPOINT ["dotnet", "Schedular.API.dll", "--urls=http://0.0.0.0:80"]
EXPOSE 80

#FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
#WORKDIR /app
#EXPOSE 80

#FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
#WORKDIR /src
#COPY ["src/Schedular.API/Schedular.API.csproj", "src/Schedular.API/"]
#RUN dotnet restore "src/Schedular.API/Schedular.API.csproj"
#COPY . .
#WORKDIR "/src/src/Schedular.API"
#RUN dotnet build "Schedular.API.csproj" -c Release -o /app/build

#FROM build AS publish
#RUN dotnet publish "Schedular.API.csproj" -c Release -o /app/publish

#FROM base AS final
#WORKDIR /app
#COPY --from=publish /app/publish .
#ENTRYPOINT ["dotnet", "Schedular.API.dll"]
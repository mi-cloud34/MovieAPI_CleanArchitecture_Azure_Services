# Hata ayıklama kapsayıcınızı özelleştirme ve Visual Studio’nun daha hızlı hata ayıklama için görüntülerinizi derlemek üzere bu Dockerfile'ı nasıl kullandığı hakkında bilgi edinmek için https://aka.ms/customizecontainer sayfasına bakın.

# Kapsayıcıları oluşturan veya çalıştıran konak makinelerinin işletim sistemine bağlı olarak FROM deyiminde belirtilen görüntünün değiştirilmesi gerekir.
# Daha fazla bilgi edinmek için https://aka.ms/containercompat sayfasına bakın

# Bu aşama, VS'den hızlı modda çalıştırıldığında kullanılır (Hata ayıklama yapılandırması için varsayılan olarak ayarlıdır)
FROM mcr.microsoft.com/dotnet/aspnet:9.0-windowsservercore-ltsc2019 AS base
USER ContainerUser
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Bu aşama, hizmet projesini oluşturmak için kullanılır
FROM mcr.microsoft.com/dotnet/sdk:9.0-windowsservercore-ltsc2019 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MovieAPI.WebAPI/MovieAPI.WebAPI.csproj", "MovieAPI.WebAPI/"]
COPY ["Core/Core.Security/Core.Security.csproj", "Core/Core.Security/"]
COPY ["Core/Core.FileStorage/Core.FileStorage.csproj", "Core/Core.FileStorage/"]
COPY ["Core/Core.Persistence/Core.Persistence.csproj", "Core/Core.Persistence/"]
COPY ["MovieAPI.Application/MovieAPI.Application.csproj", "MovieAPI.Application/"]
COPY ["Core/Core.Application/Core.Application.csproj", "Core/Core.Application/"]
COPY ["Core/Core.CrossCuttingConcerns/Core.CrossCuttingConcerns.csproj", "Core/Core.CrossCuttingConcerns/"]
COPY ["Core/Core.Mailing/Core.Mailing.csproj", "Core/Core.Mailing/"]
COPY ["MovieAPI.Domain/MovieAPI.Domain.csproj", "MovieAPI.Domain/"]
COPY ["MovieAPI.Persistence/MovieAPI.Persistence.csproj", "MovieAPI.Persistence/"]
COPY ["MovieAPI.ServiceDefaults/MovieAPI.ServiceDefaults.csproj", "MovieAPI.ServiceDefaults/"]
RUN dotnet restore "./MovieAPI.WebAPI/MovieAPI.WebAPI.csproj"
COPY . .
WORKDIR "/src/MovieAPI.WebAPI"
RUN dotnet build "./MovieAPI.WebAPI.csproj" -c %BUILD_CONFIGURATION% -o /app/build

# Bu aşama, son aşamaya kopyalanacak hizmet projesini yayımlamak için kullanılır
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MovieAPI.WebAPI.csproj" -c %BUILD_CONFIGURATION% -o /app/publish /p:UseAppHost=false

# Bu aşama üretimde veya VS'den normal modda çalıştırıldığında kullanılır (Hata Ayıklama yapılandırması kullanılmazken varsayılan olarak ayarlıdır)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MovieAPI.WebAPI.dll"]
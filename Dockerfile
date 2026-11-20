FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/EShop.Web/ ./EShop.Web/
RUN dotnet publish EShop.Web -c Release -o /out --no-self-contained

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
ENV OrderDirectory=/data/orders
RUN mkdir -p /data/orders && chown -R app:app /data
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "EShop.Web.dll"]

# AÜ Hub web sitesinin Docker imajı.
# 1. aşamada .NET SDK ile proje derlenir, 2. aşamada sadece çalıştırma ortamı (ASP.NET) kullanılır.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS derleme
WORKDIR /kaynak
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1

# Önce sadece proje dosyası kopyalanır: paketler değişmedikçe bu adım önbellekten gelir.
COPY KampusPortali/KampusPortali.csproj KampusPortali/
RUN dotnet restore KampusPortali/KampusPortali.csproj

COPY KampusPortali/ KampusPortali/
RUN dotnet publish KampusPortali/KampusPortali.csproj -c Release -o /yayin --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /uygulama

# Oturum çerezlerini şifreleyen anahtarlar bu klasörde tutulur (docker-compose'da kalıcı birime bağlanır).
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R app:app /home/app/.aspnet

COPY --from=derleme /yayin .

# 8080: site portu.
# FORWARDEDHEADERS: bulutta HTTPS'i önündeki sunucu karşılar; uygulama isteğin HTTPS geldiğini bu başlıklardan anlar.
# VeritabaniniGuncelle: açılışta eksik migration'lar uygulanır.
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
    VeritabaniniGuncelle=true \
    TZ=Europe/Istanbul

EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "KampusPortali.dll"]

# -------- build stage --------
FROM mcr.microsoft.com/dotnet/sdk:10.0@sha256:25d14b400b75fa4e89d5bd4487a92a604a4e409ab65becb91821e7dc4ac7f81f AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /out --no-restore

# -------- runtime stage --------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /out/ ./

# OpenShift/SELinux friendly permissions:
# - group 0
# - group permissions = user permissions
# RUN chgrp -R 0 /app && chmod - g=u /app

# --- add custom CA ---
USER root
COPY Certs/ca.crt /usr/local/share/ca-certificates/crimsonshroud-ca.crt
RUN update-ca-certificates
# вернёмся к "не задаём USER", чтобы OpenShift мог подставить random UID
# (можно просто не указывать USER дальше)
# --- end custom CA ---

ENV ASPNETCORE_ENVIRONMENT=Production
# (опционально) и DOTNET_ENVIRONMENT тоже можно оставить
ENV DOTNET_ENVIRONMENT=Production

# Важно: не задаём USER, чтобы OpenShift мог подставить random UID
ENTRYPOINT ["dotnet", "/app/Gateway.dll"]

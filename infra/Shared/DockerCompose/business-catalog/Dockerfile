# syntax=docker/dockerfile:1.20.0
# Build artifact only. No service, credentials, SQL or running API.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ENV DOTNET_PROCESSOR_COUNT=1 DOTNET_GCHeapHardLimit=0x40000000
RUN apt-get update && apt-get install -y --no-install-recommends python3 \
    && rm -rf /var/lib/apt/lists/*
COPY Directory.Build.props Directory.Build.targets ./
COPY --parents src/**/*.csproj src/**/Directory.Build.targets src/Studio/**/appsettings.json \
    src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot/applications.json ./
COPY scripts/operational/project-business-catalog.py scripts/operational/project-business-catalog.py
RUN --mount=type=cache,id=yeshua-nuget,target=/root/.nuget/packages,sharing=locked \
    python3 scripts/operational/project-business-catalog.py --restore-only
COPY src/Engine/ src/Engine/
COPY src/Studio/ src/Studio/
COPY src/CQRS/ src/CQRS/
ARG YESHUA_COMMIT_SHA=UNSET
ARG YESHUA_PUBLIC_ORIGIN=https://playsis.com.br
RUN --network=none --mount=type=cache,id=yeshua-nuget,target=/root/.nuget/packages,sharing=locked \
    python3 scripts/operational/project-business-catalog.py --build-all --no-restore --output /catalog \
      --origin "$YESHUA_PUBLIC_ORIGIN" --commit-sha "$YESHUA_COMMIT_SHA"

FROM scratch
COPY --from=build /catalog /catalog

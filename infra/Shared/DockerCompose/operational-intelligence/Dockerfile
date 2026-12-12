# syntax=docker/dockerfile:1.20.0
ARG YESHUA_BUSINESS_CATALOG_IMAGE=yeshua-business-catalog:latest
FROM ${YESHUA_BUSINESS_CATALOG_IMAGE} AS business-catalog
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/Yeshua.OperationalIntelligence.Api.csproj src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/
COPY src/OperationalIntelligence/Yeshua.OperationalIntelligence.Migration/Yeshua.OperationalIntelligence.Migration.csproj src/OperationalIntelligence/Yeshua.OperationalIntelligence.Migration/
COPY src/CQRS/Application/Yeshua.CQRS.Application.Command/Yeshua.CQRS.Application.Command.csproj src/CQRS/Application/Yeshua.CQRS.Application.Command/
COPY src/CQRS/Application/Yeshua.CQRS.Application.RepositoryInterfaces/Yeshua.CQRS.Application.RepositoryInterfaces.csproj src/CQRS/Application/Yeshua.CQRS.Application.RepositoryInterfaces/
COPY src/CQRS/Application/Yeshua.Central.CQRS.Application.RepositoryInterfaces/Yeshua.Central.CQRS.Application.RepositoryInterfaces.csproj src/CQRS/Application/Yeshua.Central.CQRS.Application.RepositoryInterfaces/
COPY src/CQRS/Domain/Yeshua.CQRS.Domain/Yeshua.CQRS.Domain.csproj src/CQRS/Domain/Yeshua.CQRS.Domain/
COPY src/CQRS/Domain/Yeshua.Central.CQRS.Domain/Yeshua.Central.CQRS.Domain.csproj src/CQRS/Domain/Yeshua.Central.CQRS.Domain/
COPY src/CQRS/Infrastructure/Yeshua.CQRS.Infrastructure.Shared/Yeshua.CQRS.Infrastructure.Shared.csproj src/CQRS/Infrastructure/Yeshua.CQRS.Infrastructure.Shared/
COPY src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/Yeshua.Central.CQRS.Infrastructure.Shared.csproj src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/
ENV DOTNET_PROCESSOR_COUNT=1 DOTNET_GCHeapHardLimit=0x20000000
RUN --mount=type=cache,id=yeshua-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet restore src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/Yeshua.OperationalIntelligence.Api.csproj --disable-parallel
RUN --mount=type=cache,id=yeshua-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet restore src/OperationalIntelligence/Yeshua.OperationalIntelligence.Migration/Yeshua.OperationalIntelligence.Migration.csproj --disable-parallel
COPY src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/ src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/
COPY src/OperationalIntelligence/Yeshua.OperationalIntelligence.Migration/ src/OperationalIntelligence/Yeshua.OperationalIntelligence.Migration/
COPY src/CQRS/Application/Yeshua.CQRS.Application.Command/ src/CQRS/Application/Yeshua.CQRS.Application.Command/
COPY src/CQRS/Application/Yeshua.CQRS.Application.RepositoryInterfaces/ src/CQRS/Application/Yeshua.CQRS.Application.RepositoryInterfaces/
COPY src/CQRS/Application/Yeshua.Central.CQRS.Application.RepositoryInterfaces/ src/CQRS/Application/Yeshua.Central.CQRS.Application.RepositoryInterfaces/
COPY src/CQRS/Domain/Yeshua.CQRS.Domain/ src/CQRS/Domain/Yeshua.CQRS.Domain/
COPY src/CQRS/Domain/Yeshua.Central.CQRS.Domain/ src/CQRS/Domain/Yeshua.Central.CQRS.Domain/
COPY src/CQRS/Infrastructure/Yeshua.CQRS.Infrastructure.Shared/ src/CQRS/Infrastructure/Yeshua.CQRS.Infrastructure.Shared/
COPY src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/ src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/
COPY --from=business-catalog /catalog/ src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/Custon/BusinessMcp/Catalog/
# A cached restore layer does not guarantee the disposable NuGet mount survived GC.
RUN --mount=type=cache,id=yeshua-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet publish src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/Yeshua.OperationalIntelligence.Api.csproj -p:RestoreForce=true -p:RestoreDisableParallel=true -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -o /app/publish
RUN --mount=type=cache,id=yeshua-nuget,target=/root/.nuget/packages,sharing=locked \
    dotnet publish src/OperationalIntelligence/Yeshua.OperationalIntelligence.Migration/Yeshua.OperationalIntelligence.Migration.csproj -p:RestoreForce=true -p:RestoreDisableParallel=true -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -o /app/migration

FROM mcr.microsoft.com/dotnet/sdk:8.0

ARG NODE_MAJOR=22
ARG TUNNEL_CLIENT_VERSION=v0.0.18

ENV DEBIAN_FRONTEND=noninteractive

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        ca-certificates \
        curl \
        dnsutils \
        git \
        gosu \
        iputils-ping \
        jq \
        openssh-client \
        procps \
        python3 \
        python3-pip \
        python3-venv \
        ffmpeg \
        ripgrep \
        rsync \
        unzip \
        zip \
    && curl -fsSL "https://deb.nodesource.com/setup_${NODE_MAJOR}.x" | bash - \
    && apt-get install -y --no-install-recommends nodejs \
    && rm -rf /var/lib/apt/lists/*

COPY infra/Clinica/DockerCompose/codex-executor/requirements.txt /opt/task-runtime-requirements.txt
RUN python3 -m venv /opt/task-runtime \
    && /opt/task-runtime/bin/pip install --no-cache-dir -r /opt/task-runtime-requirements.txt
COPY --chmod=0755 infra/Clinica/DockerCompose/codex-executor/ /opt/clinica-executor/
RUN find /opt/clinica-executor -type f -exec chmod 0644 {} + \
    && chmod 0755 /opt/clinica-executor/supervise.sh

RUN archive="tunnel-client-${TUNNEL_CLIENT_VERSION}-linux-$(dpkg --print-architecture).zip" \
    && release="https://github.com/openai/tunnel-client/releases/download/${TUNNEL_CLIENT_VERSION}" \
    && curl -fsSL "$release/$archive" -o "/tmp/$archive" \
    && curl -fsSL "$release/SHA256SUMS.txt" -o /tmp/tunnel-checksums \
    && cd /tmp \
    && grep -F "$archive" tunnel-checksums | sha256sum -c - \
    && mkdir -p /opt/yeshua-mcp-tunnel \
    && unzip -q "$archive" -d /opt/yeshua-mcp-tunnel \
    && chmod +x /opt/yeshua-mcp-tunnel/tunnel-client /opt/yeshua-mcp-tunnel/cloudflared \
    && rm -f "/tmp/$archive" /tmp/tunnel-checksums

RUN useradd --create-home --shell /bin/bash agent \
    && mkdir -p /workspace /app/agent \
    && chown -R agent:agent /workspace /app

USER agent
RUN PYTHONPATH=/opt/clinica-executor /opt/task-runtime/bin/python -c "from executor import TASKS; from pathlib import Path; [p.read_text() for p in Path('/opt/clinica-executor').rglob('*.py')]; assert TASKS"
WORKDIR /app

ENV HOME=/home/agent \
    NPM_CONFIG_PREFIX=/home/agent/.npm-global \
    CODEX_HOME=/home/agent/.codex \
    CODEX_INSTALL_DIR=/home/agent/.local/bin \
    CODEX_NON_INTERACTIVE=1 \
    PATH=/opt/yeshua-mcp-tunnel:/home/agent/.local/bin:/home/agent/.npm-global/bin:/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin

RUN mkdir -p "$NPM_CONFIG_PREFIX" "$CODEX_INSTALL_DIR" "$CODEX_HOME" \
    && npm install -g @anthropic-ai/claude-code@2.1.323 @openai/codex@0.164.0 \
    && npm cache clean --force

COPY --chown=agent:agent infra/Shared/DockerCompose/operational-intelligence/agent/package.json infra/Shared/DockerCompose/operational-intelligence/agent/package-lock.json /app/agent/
RUN npm ci --prefix /app/agent --omit=dev && npm cache clean --force

USER root
COPY infra/Shared/DockerCompose/operational-intelligence/entrypoint.sh /usr/local/bin/yeshua-agent-entrypoint
COPY infra/Shared/DockerCompose/operational-intelligence/yeshua-agent-health.sh /usr/local/bin/yeshua-agent-health
COPY infra/Shared/DockerCompose/operational-intelligence/yeshua-agent-sync.sh /usr/local/bin/yeshua-agent-sync
RUN chmod +x \
      /usr/local/bin/yeshua-agent-entrypoint \
      /usr/local/bin/yeshua-agent-health \
      /usr/local/bin/yeshua-agent-sync

COPY --from=build --chown=agent:agent /app/publish /app/
COPY --from=build --chown=agent:agent /app/migration /app/migration/
COPY --chown=agent:agent infra/Shared/DockerCompose/operational-intelligence/agent/ /app/agent/
COPY --chown=root:agent --chmod=0640 infra/private/credentials.py /opt/yeshua-private/credentials.py
# The deploy checkout uses umask 077; never inherit its source file mode.
RUN chmod 0755 /opt/yeshua-private \
    && gosu agent python3 /opt/yeshua-private/credentials.py studio --help > /dev/null

ENV ASPNETCORE_URLS="http://0.0.0.0:5728;http://127.0.0.1:5729"
EXPOSE 5728
HEALTHCHECK --interval=30s --timeout=5s --start-period=30s CMD curl -fsS http://127.0.0.1:5728/api/health || exit 1
ENTRYPOINT ["yeshua-agent-entrypoint"]
CMD ["dotnet", "Yeshua.OperationalIntelligence.Api.dll"]

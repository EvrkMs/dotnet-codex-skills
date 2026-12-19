FROM mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff
RUN apt-get update && DEBIAN_FRONTEND=noninteractive apt-get install -y --no-install-recommends clang zlib1g-dev libfontconfig1 fonts-dejavu-core xvfb xauth libice6 libsm6 libx11-6 libgl1 libgl1-mesa-dri && rm -rf /var/lib/apt/lists/*

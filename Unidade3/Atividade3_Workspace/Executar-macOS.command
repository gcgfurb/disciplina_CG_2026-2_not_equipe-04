#!/bin/sh
set -eu

workspace=$(CDPATH='' cd "$(dirname "$0")" && pwd)

# O Terminal aberto pelo Finder pode usar um PATH diferente do terminal interativo.
export PATH="$PATH:/usr/local/share/dotnet:$HOME/.dotnet:/opt/homebrew/bin:/usr/local/bin"

if ! command -v dotnet >/dev/null 2>&1 || ! dotnet --list-sdks | grep -q '^10\.'; then
    printf '%s\n' 'Instale o SDK .NET 10 para macOS e execute este arquivo novamente.' >&2
    printf '%s\n' 'https://dotnet.microsoft.com/download/dotnet/10.0' >&2
    exit 1
fi

exec dotnet run --project "$workspace/CG_N3-2/CG_N3.csproj" --configuration Release

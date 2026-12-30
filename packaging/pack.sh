#!/usr/bin/env bash
#
# Builds the NuGet packages of Enigma.Avalonia.Desktop and Enigma.Avalonia.Mobile into
# artifacts/, at the root of the repository. Runs, from wherever it is started:
#
#   1. git clean -dxf    deletes every file git does not track, ignored ones included
#                        (bin/, obj/, artifacts/, .vs/, and any new file not yet added)
#   2. dotnet pack       both libraries, in Release
#
# The version is the <Version> of the two projects, which must be the same. It pushes nothing:
# docs/RELEASE.md has the rest of a release.
#
# git and the .NET 10 SDK must be on the PATH. Everything is checked before anything is deleted.

set -euo pipefail

readonly libraries=(Enigma.Avalonia.Desktop Enigma.Avalonia.Mobile)

fail() {
    echo "pack: $1" >&2
    exit 1
}

step() {
    printf '\n==> %s\n' "$1"
}

# Resolved from this script rather than the current directory, so it runs from anywhere.
root=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)
readonly root

command -v git > /dev/null || fail 'git is not on the PATH.'
command -v dotnet > /dev/null || fail 'dotnet is not on the PATH: install the .NET 10 SDK.'

# In a copy without its own .git, inside another repository, git clean would delete the sources.
prefix=$(git -C "$root" rev-parse --show-prefix 2> /dev/null) || fail "$root is not a git repository."
[[ -z $prefix ]] || fail "$root is not the root of its git repository."

version=''
for library in "${libraries[@]}"; do
    found=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$root/src/$library/$library.csproj")
    [[ -n $found ]] || fail "$library.csproj has no <Version>."
    [[ -z $version || $found == "$version" ]] \
        || fail "$library is at $found, but ${libraries[0]} is at $version: they are released together."
    version=$found
done

# dotnet takes the SDK version from the global.json above the current directory, which git clean may
# also be about to delete.
cd -- "$root"

step 'Cleaning the repository: git clean -dxf'
git clean -dxf

for library in "${libraries[@]}"; do
    step "Packing $library $version"
    dotnet pack "$root/src/$library/$library.csproj" -c Release -o "$root/artifacts"
done

step "Packages in $root/artifacts"
ls -1 "$root/artifacts"

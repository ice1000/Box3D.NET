#!/bin/bash
# compare.sh <h|r|w> [steps]
# Steps the same scene in C and in C# and reports the first step with another world state.
# Scenes: h falling hinges, r falling ragdolls, w wave pile. Needs zig, and box3d next to Box3D.NET.
set -e
here=$(cd "$(dirname "$0")" && pwd); src=${B3_SRC:-$here/../../../box3d}; out=$here/bin/c; exe=$out/compare.exe
scene=${1:-w}; steps=${2:-300}
if [ ! -f "$exe" ]; then
  mkdir -p "$out"
  cd "$src"
  flags="-std=gnu17 -O2 -ffp-contract=off -fno-sanitize=undefined -DBOX3D_VALIDATE -D_CRT_SECURE_NO_WARNINGS -w -Iinclude -Isrc -Ishared"
  for f in src/*.c shared/determinism.c shared/human.c shared/utils.c "$here/compare.c"; do
    simd=; [ "$(basename $f)" = wide8.c ] && simd=-mavx2
    zig cc $flags $simd -c "$(cygpath -m "$f" 2>/dev/null || echo "$f")" -o "$(cygpath -m "$out" 2>/dev/null || echo "$out")/$(basename $f .c).o"
  done
  zig cc "$out"/*.o -o "$exe"
fi
cd "$here"
dotnet build -c Release -nologo -v q > "$out/build.txt" || { cat "$out/build.txt"; exit 1; }
"$exe" $scene $steps > "$out/c.txt"
dotnet bin/Release/net10.0/Compare.dll $scene $steps > "$out/cs.txt"
if cmp -s "$out/c.txt" <(tr -d '\r' < "$out/cs.txt") || diff -q --strip-trailing-cr "$out/c.txt" "$out/cs.txt" > /dev/null; then
  echo "identical for $steps steps"
else
  echo "first difference (step hash):"; diff --strip-trailing-cr "$out/c.txt" "$out/cs.txt" | sed -n 2p
  echo "add the step as a third argument to either program to print all bodies and contacts"
  exit 1
fi

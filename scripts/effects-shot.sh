#!/usr/bin/env bash
# usage: effects-shot.sh <sheet.png> [--card]   the seven effects of a character on two people of a real package, one picture each, and a check of them (--card: Forward+ on the graphics card, for the picture in the docs)
set -euo pipefail
cd "$(dirname "$0")/.."
out="$1"
content="${EVIL_EFFECTS_CONTENT:-/mnt/hdd/projects/turn-based-game/game/content}"
frames="$(mktemp -d)"
log="$(mktemp)"
trap 'rm -rf "$frames" "$log"' EXIT
if [ "${2:-}" = "--card" ]; then
  godot="${EVIL_GODOT:-/mnt/hdd/tools/godot-4.7.2/Godot_v4.7.2-stable_mono_linux.x86_64}"
  xvfb-run -a -s "-screen 0 1600x900x24" systemd-run --user --scope -p MemoryMax=3G --quiet timeout 300 "$godot" --path samples/OrbitDemo --rendering-driver vulkan --rendering-method forward_plus --audio-driver Dummy -- --effects "$content" --capture "$frames/shot.png" > "$log" 2>&1 || true
else
  bash scripts/godot.sh samples/OrbitDemo -- --effects "$content" --capture "$frames/shot.png" > "$log"
fi
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$log" || ! grep -q "first scene EffectsScene" "$log"; then
  cat "$log" >&2
  echo "the effects scene did not start, reported an error or left Godot objects behind" >&2
  exit 1
fi
python3 -I scripts/effects-check.py "$frames/shot"
montage "$frames/shot-1.png" "$frames/shot-2.png" "$frames/shot-3.png" "$frames/shot-4.png" "$frames/shot-5.png" "$frames/shot-6.png" "$frames/shot-7.png" -tile 4x2 -geometry 640x360+2+2 -background "#101010" "$out"
echo "saved $out"

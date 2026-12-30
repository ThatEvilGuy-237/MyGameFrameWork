#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
out="$1"
renderer="${2:-}"
content="${EVIL_SHADING_CONTENT:-/mnt/hdd/projects/MyGameFrameWork-data/plain-people}"
package="$content/characters/postman"
frames="$(mktemp -d)"
log="$(mktemp)"
trap 'rm -rf "$frames" "$log"' EXIT
if [ "$renderer" = "--card" ]; then
  godot="${EVIL_GODOT:-/mnt/hdd/tools/godot-4.7.2/Godot_v4.7.2-stable_mono_linux.x86_64}"
  Xvfb :95 -screen 0 1600x900x24 > /dev/null 2>&1 &
  display=$!
  sleep 1
  DISPLAY=:95 systemd-run --user --scope -p MemoryMax=2G --quiet timeout 300 "$godot" --path samples/OrbitDemo --rendering-driver vulkan --rendering-method forward_plus --audio-driver Dummy -- --shading "$content" --capture "$frames/shot.png" > "$log" 2>&1 || true
  kill "$display" 2> /dev/null || true
else
  bash scripts/godot.sh samples/OrbitDemo -- --shading "$content" --capture "$frames/shot.png" > "$log"
fi
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$log" || ! grep -q "first scene ShadingScene" "$log"; then
  cat "$log" >&2
  echo "the shading scene did not start, reported an error or left Godot objects behind" >&2
  exit 1
fi
grep -E "Using Device|shading:" "$log"
python3 -I scripts/shading-check.py "$package" "$frames/shot"
rows=()
for view in 0 1 2; do
  convert "$frames/shot-0$view.png" "$frames/shot-1$view.png" "$frames/shot-2$view.png" +append -resize 50% "$frames/row$view.png"
  rows+=("$frames/row$view.png")
done
convert "${rows[@]}" -append "$out"
echo "saved $out"

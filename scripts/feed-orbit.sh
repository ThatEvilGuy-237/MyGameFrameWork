#!/usr/bin/env bash
set -uo pipefail
out="$1"
log="$2"
renderer="${3:-}"
cd "$(dirname "$0")/.."
godot="${EVIL_GODOT:-/mnt/hdd/tools/godot-4.7.2/Godot_v4.7.2-stable_mono_linux.x86_64}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
rm -f "$out"/fed-*.png "$out/orbit-fed.png"

fail() {
  echo "$1" >&2
  exit 1
}

if [ "$renderer" = "--card" ]; then
  run=(systemd-run --user --scope -p MemoryMax=2G --quiet timeout 300 "$godot" --path samples/OrbitDemo --rendering-driver vulkan --rendering-method mobile --audio-driver Dummy)
else
  run=(bash scripts/godot.sh samples/OrbitDemo)
fi
xvfb-run -a -s "-screen 0 1920x1080x24" "${run[@]}" -- --feed "$out" --exit-code 3 > "$log" 2>&1
code=$?
[ "$code" = 3 ] || fail "the fed demo quit with exit code $code, not the 3 it was given (Escape, fed from code, quits with it)"
for seen in "fed: arguments --feed $out --exit-code 3" "spinning: False" "hover: pawn-blue" "selected: pawn-blue" "action: Attack" "side: hovered"; do
  grep -qF "$seen" "$log" || fail "the fed run never showed '$seen'"
done
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$log"; then
  grep -E "leaked at exit|were leaked|still in use at exit|ERROR" "$log" >&2
  fail "the fed demo reported an error or left Godot objects behind"
fi
for shot in fed-1-pawn fed-2-button fed-3-side; do
  [ "$(identify -format %w "$out/$shot.png" 2> /dev/null)" = 1920 ] || fail "$shot.png is not as wide as the 1920 pixel window"
done

spot() {
  grep -oE "fed: pointer to $1 at [0-9]+,[0-9]+" "$log" | tail -n 1 | sed -E 's/.* at //'
}
attack="$(spot Attack)"
side="$(spot "Side button")"
[ -n "$attack" ] && [ -n "$side" ] || fail "the fed run never said where it pointed"
grep -E "Using Device|fed: |hover: pawn-blue|selected:|action:|side: hovered|spinning:" "$log"
convert "$out/fed-2-button.png" -depth 8 ppm:- | python3 -I scripts/hover-check.py 1600x720 "$attack" 150x46 3E63DD lit "Attack under the pointer" || exit 1
convert "$out/fed-3-side.png" -depth 8 ppm:- | python3 -I scripts/hover-check.py 1600x720 "$side" 240x56 3E63DD lit "Side button under the pointer" || exit 1
convert "$out/fed-3-side.png" -depth 8 ppm:- | python3 -I scripts/hover-check.py 1600x720 "$attack" 150x46 3E63DD unlit "Attack after the pointer left" || exit 1
convert "$out/fed-1-pawn.png" "$out/fed-2-button.png" "$out/fed-3-side.png" -resize 50% +append "$out/orbit-fed.png"
echo "saved $out/orbit-fed.png"

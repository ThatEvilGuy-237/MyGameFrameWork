#!/usr/bin/env bash
set -uo pipefail
cd "$(dirname "$0")/.."
out="$1"
renderer="${2:-}"
package="${EVIL_WALK_PACKAGE:-/mnt/hdd/projects/turn-based-game-data/packages/postman}"
godot="${EVIL_GODOT:-/mnt/hdd/tools/godot-4.7.2/Godot_v4.7.2-stable_mono_linux.x86_64}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
log="$out/street.log"
rm -f "$out"/street-*.png "$log"

fail() {
  echo "$1" >&2
  exit 1
}

godot_run=(systemd-run --user --scope -p MemoryMax=2G --quiet timeout 1800 "$godot" --path samples/OrbitDemo --audio-driver Dummy --fixed-fps 60)
case "$renderer" in
  --card) run=("${godot_run[@]}" --rendering-driver vulkan --rendering-method mobile) ;;
  --software) run=(env VK_DRIVER_FILES=/usr/share/vulkan/icd.d/lvp_icd.json "${godot_run[@]}" --rendering-driver vulkan --rendering-method mobile) ;;
  *) run=("${godot_run[@]}" --rendering-driver opengl3 --rendering-method gl_compatibility) ;;
esac
xvfb-run -a -s "-screen 0 1920x1080x24" "${run[@]}" -- --street "$package" --capture "$out/street.png" > "$log" 2>&1
code=$?
[ "$code" = 0 ] || fail "the street demo quit with exit code $code (log: $log)"
for seen in "street: " "walk: 4" "walk: sign at" "walk: label at" "street: M at" "map: built in" "map: under the pointer: place-2-1" "street: back" "map: shown again as it was" "walk: over"; do
  grep -qF "$seen" "$log" || fail "the street demo never showed '$seen' (log: $log)"
done
[ "$(grep -c "map: built in" "$log")" = 1 ] || fail "the map was built more than once; set aside, it comes back as it was"
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$log"; then
  grep -E "leaked at exit|were leaked|still in use at exit|ERROR" "$log" >&2
  fail "the street demo reported an error or left Godot objects behind"
fi
for shot in walk map back; do
  [ "$(identify -format %wx%h "$out/street-$shot.png" 2> /dev/null)" = 1920x1080 ] || fail "street-$shot.png is not 1920 by 1080"
done
grep -E "Using Device|^street: |^walk: [0-9a-z-]+ at|^walk: [0-9]|^map: " "$log"
spot() {
  grep -oE "walk: $1 at [0-9,]+" "$log" | tail -n 1 | sed -E 's/.* at //'
}
convert "$out/street-walk.png" -depth 8 ppm:- | python3 -I scripts/street-check.py sign "$(spot sign)" "$(spot label)" || exit 1
convert "$out/street-map.png" -depth 8 ppm:- | python3 -I scripts/street-check.py brighter "$(spot place-2-1)" "$(spot place-2-0)" || exit 1
echo "saved $out/street-walk.png $out/street-map.png $out/street-back.png"

#!/usr/bin/env bash
set -uo pipefail
cd "$(dirname "$0")/.."
out="$1"
package="${EVIL_MOVES_PACKAGE:-/mnt/hdd/projects/turn-based-game-data/packages/angus}"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
log="$out/moves.log"
rm -f "$out"/moves-*.png "$log"

fail() {
  echo "$1" >&2
  exit 1
}

bash scripts/godot.sh samples/OrbitDemo -- --moves "$package" --capture "$out/moves.png" > "$log" 2>&1
code=$?
[ "$code" = 0 ] || fail "the moves demo quit with exit code $code (log: $log)"
grep -qE "^moves: [1-9][0-9]* clips that travel" "$log" || fail "the package at $package has no clip that travels (log: $log)"
grep -q "^moves: over" "$log" || fail "the moves demo never played every clip (log: $log)"
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$log"; then
  grep -E "leaked at exit|were leaked|still in use at exit|ERROR" "$log" >&2
  fail "the moves demo reported an error or left Godot objects behind"
fi
grep -E "^moves: .* carried" "$log" | while read -r line; do
  carried="$(echo "$line" | sed -E 's/.* carried ([0-9.]+) to .*/\1/')"
  short="$(echo "$line" | sed -E 's/.* the last frame ([0-9.]+) short/\1/')"
  python3 -I -c "import sys; c, s = float(sys.argv[1]), float(sys.argv[2]); sys.exit(0 if c > 0.05 and s <= 0.05 * c else 1)" "$carried" "$short" || fail "a move did not follow its path: $line"
  clip="$(echo "$line" | sed -E 's/^moves: ([^ ]+) carried.*/\1/')"
  [ -s "$out/moves-$clip.png" ] || fail "no picture of $clip half way"
  echo "ok $line"
done || exit 1
echo "saved $out/moves-*.png"

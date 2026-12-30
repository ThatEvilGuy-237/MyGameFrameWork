#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

shots="${EVIL_ENGINE_SHOTS:-documents/screenshots}"
mkdir -p "$shots"
shots="$(cd "$shots" && pwd)"

echo "== code style (explicit types, constructor then statements)"
python3 -I scripts/style-check.py | tail -n 1

echo "== clean code (object oriented, no duplicates, may only get better)"
python3 -I scripts/clean-code-check.py

echo "== the Make a Game note shows the game template as it is"
python3 -I scripts/make-a-game.py

echo "== build (warnings are errors)"
dotnet build EvilEngine.slnx -nologo -v q

echo "== pure tests"
dotnet tests/Evil.Engine.Tests/bin/Debug/net10.0/Evil.Engine.Tests.dll | tail -n 1

echo "== Godot tests (inside Godot, headless)"
godot_tests="$(mktemp)"
if ! bash scripts/godot.sh --headless tests/Evil.Engine.GodotTests > "$godot_tests"; then
  grep -E "FAIL|passed" "$godot_tests" >&2 || cat "$godot_tests" >&2
  rm -f "$godot_tests"
  echo "Godot tests failed" >&2
  exit 1
fi
grep -E "FAIL|Godot tests passed" "$godot_tests"
if grep -qE "leaked at exit|were leaked" "$godot_tests"; then
  grep -E "leaked at exit|were leaked|Pages in use" "$godot_tests" >&2
  rm -f "$godot_tests"
  echo "Godot reported leaked objects: a test or the engine does not free what it made" >&2
  exit 1
fi
rm -f "$godot_tests"

echo "== Godot drawing tests (inside Godot under xvfb, Compatibility renderer, read from the drawn picture)"
drawing_tests="$(mktemp)"
if ! bash scripts/godot.sh tests/Evil.Engine.GodotTests -- --drawing > "$drawing_tests"; then
  grep -E "FAIL|passed" "$drawing_tests" >&2 || cat "$drawing_tests" >&2
  rm -f "$drawing_tests"
  echo "Godot drawing tests failed" >&2
  exit 1
fi
grep -E "FAIL|Godot drawing tests passed" "$drawing_tests"
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$drawing_tests"; then
  grep -E "leaked at exit|were leaked|still in use at exit|ERROR" "$drawing_tests" >&2
  rm -f "$drawing_tests"
  echo "the drawing tests reported an error or left Godot objects behind" >&2
  exit 1
fi
rm -f "$drawing_tests"

if [ -f "${EVIL_SOFTWARE_VULKAN:-/usr/share/vulkan/icd.d/lvp_icd.json}" ]; then
  echo "== the same drawing tests with a game's own renderer (Forward+, on the processor)"
  forward_tests="$(mktemp)"
  if ! bash scripts/drawing-forward.sh "$forward_tests" || grep -qE "^ERROR|were leaked" "$forward_tests"; then
    grep -E "FAIL|passed|^ERROR|were leaked|crash" "$forward_tests" >&2 || tail -20 "$forward_tests" >&2
    rm -f "$forward_tests"
    echo "the drawing tests failed on Forward+" >&2
    exit 1
  fi
  grep -E "Godot drawing tests passed" "$forward_tests"
  rm -f "$forward_tests"
else
  echo "== the drawing tests on Forward+: skipped, no software Vulkan here (set EVIL_SOFTWARE_VULKAN)"
fi

echo "== import OrbitDemo content (models, textures, fonts)"
bash scripts/godot.sh --headless samples/OrbitDemo --import > /dev/null

echo "== OrbitDemo in Godot, frame 90"
rm -f "$shots/orbit.png"
demo_log="$(mktemp)"
bash scripts/godot.sh samples/OrbitDemo -- --capture "$shots/orbit.png" --frame 90 | tee "$demo_log"
if grep -qE "leaked at exit|were leaked|still in use at exit" "$demo_log"; then
  echo "the demo left Godot objects behind at exit" >&2
  rm -f "$demo_log"
  exit 1
fi
if ! grep -qE '^Evil Engine [0-9.]+: "Evil Engine orbit demo" 1280x720, first scene OrbitScene' "$demo_log"; then
  echo "the engine did not say it started (the line a game prints first)" >&2
  rm -f "$demo_log"
  exit 1
fi
rm -f "$demo_log"
test -s "$shots/orbit.png" || { echo "no frame was captured" >&2; exit 1; }
echo "saved $shots/orbit.png"

echo "== the overlay's pictures, frames, edges and text (OrbitDemo --art), frame 10"
rm -f "$shots/overlay-art.png"
art_log="$(mktemp)"
bash scripts/godot.sh samples/OrbitDemo -- --art --capture "$shots/overlay-art.png" --frame 10 > "$art_log"
if grep -qE "leaked at exit|were leaked|still in use at exit|ERROR" "$art_log" || ! grep -q "first scene ArtScene" "$art_log"; then
  cat "$art_log" >&2
  rm -f "$art_log"
  echo "the art scene did not start, reported an error or left Godot objects behind" >&2
  exit 1
fi
rm -f "$art_log"
test -s "$shots/overlay-art.png" || { echo "no art frame was captured" >&2; exit 1; }
convert "$shots/overlay-art.png" -depth 8 ppm:- | python3 -I scripts/edge-check.py
convert "$shots/overlay-art.png" -depth 8 ppm:- | python3 -I scripts/text-fade-check.py
echo "saved $shots/overlay-art.png"

shading_content="${EVIL_SHADING_CONTENT:-/mnt/hdd/projects/MyGameFrameWork-data/plain-people}"
if [ -f "$shading_content/characters/postman/character.json" ]; then
  echo "== character shading on a real package (OrbitDemo --shading), Flat, Two tones, Two tones and outline"
  shading_sheet="$(mktemp --suffix .png)"
  bash scripts/shading-shot.sh "$shading_sheet" | grep -E "^(ok|FAIL)"
  rm -f "$shading_sheet"
else
  echo "== character shading: skipped, no package at $shading_content/characters/postman (set EVIL_SHADING_CONTENT)"
fi

effects_content="${EVIL_EFFECTS_CONTENT:-/mnt/hdd/projects/turn-based-game/game/content}"
if [ -f "$effects_content/characters/postman/character.json" ] && [ -f "$effects_content/characters/strongman/character.json" ]; then
  echo "== effects over two people (OrbitDemo --effects), and nothing left of them after Clear"
  effects_sheet="$(mktemp --suffix .png)"
  bash scripts/effects-shot.sh "$effects_sheet" | grep -E "^(ok|FAIL)"
  rm -f "$effects_sheet"
else
  echo "== effects: skipped, no packages at $effects_content/characters (set EVIL_EFFECTS_CONTENT)"
fi

walk_package="${EVIL_WALK_PACKAGE:-/mnt/hdd/projects/turn-based-game-data/packages/postman}"
if [ -f "$walk_package/character.json" ] && grep -q '"metres"' "$walk_package/character.json"; then
  echo "== the street walked and its map (OrbitDemo --street), fed from code"
  street_dir="$(mktemp -d)"
  if ! EVIL_WALK_PACKAGE="$walk_package" bash scripts/street-shot.sh "$street_dir" > "$street_dir/check.log" 2>&1; then
    cat "$street_dir/check.log" >&2
    rm -rf "$street_dir"
    exit 1
  fi
  grep -E "^(ok|FAIL)|^map: built|^walk: [0-9]|^street: [0-9]" "$street_dir/check.log"
  rm -rf "$street_dir"
else
  echo "== the street: skipped, no character package with a walk clip at $walk_package (set EVIL_WALK_PACKAGE)"
fi

moves_package="${EVIL_MOVES_PACKAGE:-/mnt/hdd/projects/turn-based-game-data/packages/angus}"
if [ -f "$moves_package/character.json" ] && grep -q '"travel"' "$moves_package/character.json"; then
  echo "== clips that carry a character along a path (OrbitDemo --moves)"
  moves_dir="$(mktemp -d)"
  if ! EVIL_MOVES_PACKAGE="$moves_package" bash scripts/moves-shot.sh "$moves_dir" > "$moves_dir/check.log" 2>&1; then
    cat "$moves_dir/check.log" >&2
    rm -rf "$moves_dir"
    exit 1
  fi
  grep -E "^ok " "$moves_dir/check.log"
  rm -rf "$moves_dir"
else
  echo "== moves: skipped, no character package with a travel at $moves_package (set EVIL_MOVES_PACKAGE)"
fi

if command -v xdotool >/dev/null && command -v xvfb-run >/dev/null; then
  echo "== OrbitDemo driven with real keys and mouse"
  drive_log="$(mktemp)"
  drive_audio="$(mktemp --suffix .wav)"
  rm -f "$shots/orbit-driven.png" "$drive_audio"
  if ! xvfb-run -a -s "-screen 0 1600x900x24" bash scripts/drive-orbit.sh "$shots/orbit-driven.png" "$drive_log" "$drive_audio"; then
    cat "$drive_log" >&2
    rm -f "$drive_log"
    exit 1
  fi
  for seen in "spinning: False" "selected: pawn" "zoom:" "screen: 1024x640" "arrived: pawn" "action: Attack" "sound: hit" "done: attack" "music muted: True" "recorded:"; do
    if ! grep -q "$seen" "$drive_log"; then
      echo "the driven run never showed '$seen'" >&2
      cat "$drive_log" >&2
      rm -f "$drive_log"
      exit 1
    fi
  done
  grep -E "spinning: False|selected: pawn|zoom:|screen:|action:|arrived:|done:|sound:|muted:" "$drive_log" | head -n 14
  if grep -qE "leaked at exit|were leaked|still in use at exit" "$drive_log"; then
    echo "the driven demo left Godot objects behind at exit" >&2
    rm -f "$drive_log" "$drive_audio"
    exit 1
  fi
  rm -f "$drive_log"
  test -s "$shots/orbit-driven.png" || { echo "no driven frame was captured" >&2; exit 1; }
  python3 -I scripts/audio-level.py "$drive_audio" || { rm -f "$drive_audio"; exit 1; }
  rm -f "$drive_audio"
  echo "saved $shots/orbit-driven.png"
fi

if command -v xvfb-run >/dev/null; then
  echo "== OrbitDemo fed from code (Game.Driver) in a 1920x1080 window with a side room"
  fed_dir="$(mktemp -d)"
  rm -f "$shots/orbit-fed.png"
  if ! bash scripts/feed-orbit.sh "$fed_dir" "$fed_dir/game.log" > "$fed_dir/check.log"; then
    cat "$fed_dir/check.log" "$fed_dir/game.log" >&2
    rm -rf "$fed_dir"
    exit 1
  fi
  grep -E "^fed: arguments|^hover:|^selected:|^action:|^side: hovered|under the pointer|after the pointer left" "$fed_dir/check.log"
  cp "$fed_dir/orbit-fed.png" "$shots/orbit-fed.png"
  rm -rf "$fed_dir"
  echo "saved $shots/orbit-fed.png"
fi

#!/usr/bin/env bash
# usage: drawing-forward.sh <log>   the drawing tests once more with the renderer a game uses (Forward+), on the processor (software Vulkan): some faults of Godot show only there
set -uo pipefail
cd "$(dirname "$0")/.."
log="$1"
godot="${EVIL_GODOT:-/mnt/hdd/tools/godot-4.7.2/Godot_v4.7.2-stable_mono_linux.x86_64}"
export VK_DRIVER_FILES="${EVIL_SOFTWARE_VULKAN:-/usr/share/vulkan/icd.d/lvp_icd.json}"
xvfb-run -a -s "-screen 0 1280x720x24" systemd-run --user --scope -p MemoryMax=3G --quiet timeout 300 \
  "$godot" --path tests/Evil.Engine.GodotTests --rendering-driver vulkan --rendering-method forward_plus --audio-driver Dummy -- --drawing > "$log" 2>&1

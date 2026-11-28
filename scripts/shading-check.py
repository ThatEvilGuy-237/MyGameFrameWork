import json
import subprocess
import sys

NEAR = 3
ENOUGH = 2000
NONE = 300
SHADED = 10000
UNSHADED = 5000


def shown(linear):
    return [round(255 * (12.92 * x if x <= 0.0031308 else 1.055 * x ** (1 / 2.4) - 0.055)) for x in linear]


def counts(path):
    text = subprocess.run(["convert", path, "-depth", "8", "txt:-"], capture_output=True, text=True, check=True).stdout
    found = {}
    for line in text.splitlines()[1:]:
        colour = line.split("#")[1][:6]
        found[colour] = found.get(colour, 0) + 1
    return found


def near(found, want):
    total = 0
    for colour, count in found.items():
        if max(abs(int(colour[i * 2:i * 2 + 2], 16) - want[i]) for i in range(3)) <= NEAR:
            total += count
    return total


def main():
    package, frames = sys.argv[1], sys.argv[2]
    told = json.load(open(package + "/character.json"))
    skin = next(part for part in told["body"]["parts"] if part["name"] == told["skin"])["surfaces"][0]
    lit, shade, line = shown(skin["lit"]), shown(skin["shade"]), shown(told["outline"]["colour"])
    wanted = [
        ("Flat", "0", lit, ENOUGH, None), ("Flat", "0", shade, None, UNSHADED), ("Flat", "0", line, None, NONE),
        ("Two tones", "1", lit, ENOUGH, None), ("Two tones", "1", shade, SHADED, None), ("Two tones", "1", line, None, NONE),
        ("Two tones and outline", "2", lit, ENOUGH, None), ("Two tones and outline", "2", shade, SHADED, None), ("Two tones and outline", "2", line, ENOUGH, None),
    ]
    names = {str(lit): "skin lit", str(shade): "skin shade", str(line): "outline"}
    failed = False
    for shading, index, colour, least, most in wanted:
        count = near(counts(f"{frames}-{index}1.png"), colour)
        hexed = "#%02X%02X%02X" % tuple(colour)
        good = (least is None or count >= least) and (most is None or count <= most)
        failed = failed or not good
        rule = f"at least {least}" if least is not None else f"at most {most}"
        print(f"{'ok  ' if good else 'FAIL'} {shading}, face: {names[str(colour)]} {hexed} on {count} pixels ({rule})")
    if failed:
        sys.exit("the tones on the face are not the package's tones for this shading")


main()

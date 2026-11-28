import sys

ROWS = [
    ("circle", 450, 30, 106, 106, 184),
    ("star", 440, 180, 240, 255, 320),
    ("icon", 470, 330, 404, 404, 474),
]

SEAMS = [
    ("the top band: halves on an upright line, triangles on a slant", 422, 566, 611),
    ("two triangles meeting on a slant", 435, 590, 614),
    ("halves meeting under the point", 480, 585, 592),
]

OLD_SHIFT = 74

data = sys.stdin.buffer.read()
fields = []
position = 0
while len(fields) < 4:
    while data[position:position + 1].isspace():
        position += 1
    end = position
    while not data[end:end + 1].isspace():
        end += 1
    fields.append(data[position:end])
    position = end
position += 1
if fields[0] != b"P6" or int(fields[3]) != 255:
    sys.exit("expected an 8-bit binary PPM")
width = int(fields[1])
pixels = data[position:]


def colour(x, y):
    at = (y * width + x) * 3
    return tuple(pixels[at:at + 3])


def near(a, b):
    return all(abs(a[c] - b[c]) <= 6 for c in range(3))


def blended(y, x0, x1):
    left = colour(x0, y)
    inside = colour((x0 + x1) // 2, y)
    count = 0
    for x in range(x0, x1):
        here = colour(x, y)
        if not near(here, left) and not near(here, inside):
            count += 1
    return count


def off_colour(y, x0, x1):
    ink = colour(x0, y)
    found = []
    for x in range(x0, x1 + 1):
        if not near(colour(x, y), ink):
            found.append(f"{x},{y} is {colour(x, y)} in {ink}")
    return found


failed = []
for name, y, old0, old1, new0, new1 in ROWS:
    old = blended(y, old0, old1)
    new = blended(y, new0, new1)
    print(f"{name}: {old} blended edge pixels hard, {new} smooth (row {y})")
    if new < 2:
        failed.append(f"the smooth {name} has a hard edge: fewer than two blended pixels where its outline crosses row {y}")
for name, y, x0, x1 in SEAMS:
    for label, shift in (("smooth", 0), ("hard", OLD_SHIFT)):
        found = off_colour(y, x0 - shift, x1 - shift)
        print(f"seam, {name}, {label}: {len(found)} off-colour pixels on row {y}")
        if found:
            failed.append(f"a line shows where two {label} shapes meet ({name}): " + "; ".join(found[:4]))
if failed:
    sys.exit("\n".join(failed))

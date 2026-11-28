import sys

ROWS = [
    ("circle", 450, 30, 130, 114, 214),
    ("star", 440, 222, 300, 306, 384),
    ("icon", 470, 440, 520, 524, 604),
]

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


def blended(y, x0, x1):
    left = colour(x0, y)
    inside = colour((x0 + x1) // 2, y)
    count = 0
    for x in range(x0, x1):
        here = colour(x, y)
        near_left = all(abs(here[c] - left[c]) <= 6 for c in range(3))
        near_inside = all(abs(here[c] - inside[c]) <= 6 for c in range(3))
        if not near_left and not near_inside:
            count += 1
    return count


failed = False
for name, y, old0, old1, new0, new1 in ROWS:
    old = blended(y, old0, old1)
    new = blended(y, new0, new1)
    print(f"{name}: {old} blended edge pixels in 0.4.6, {new} in 0.4.7 (row {y})")
    if new < 2:
        failed = True
if failed:
    sys.exit("a 0.4.7 shape has a hard edge: fewer than two blended pixels where its outline crosses the row")

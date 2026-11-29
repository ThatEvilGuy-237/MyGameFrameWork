import sys

PANEL = (0x1B, 0x25, 0x28)
PAIR = ("Fade 0.5: '12' plain at x 285, outlined at x 345", 280, 612, 336, 662, 60, (0xF2, 0xE6, 0xC8), 0.5)
HALO = ("Halo: outline at 0.6 round opaque letters", 492, 570, 578, 616, (0xF2, 0xC6, 0x6D), 0.6)
SLACK = 6


def read_ppm(data):
    fields = data.split(maxsplit=4)
    if fields[0] != b"P6" or int(fields[3]) != 255:
        sys.exit("expected an 8-bit binary PPM")
    return int(fields[1]), data[len(data) - int(fields[1]) * int(fields[2]) * 3:]


width, pixels = read_ppm(sys.stdin.buffer.read())


def colour(x, y):
    at = (y * width + x) * 3
    return tuple(pixels[at:at + 3])


def over(ink, share):
    return tuple(round(PANEL[c] + share * (ink[c] - PANEL[c])) for c in range(3))


def most_common(x0, y0, x1, y1, skip):
    counts = {}
    for y in range(y0, y1):
        for x in range(x0, x1):
            here = colour(x, y)
            if here != PANEL and here not in skip:
                counts[here] = counts.get(here, 0) + 1
    if not counts:
        sys.exit(f"nothing is drawn from {x0},{y0} to {x1},{y1}: the art scene moved its text")
    return max(counts, key=counts.get)


def brighter(x0, y0, x1, y1, band):
    found = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            if sum(colour(x, y)) > sum(band) + SLACK:
                found.append(f"{x},{y} is {colour(x, y)}")
    return found


failed = []
name, x0, y0, x1, y1, shift, cream, share = PAIR
letter = most_common(x0, y0, x1, y1, ())
inside = [(x, y) for y in range(y0, y1) for x in range(x0, x1) if colour(x, y) == letter]
worst = max(max(abs(colour(x + shift, y)[c] - letter[c]) for c in range(3)) for x, y in inside)
band = most_common(x0 + shift, y0, x1 + shift, y1, (letter,))
spots = brighter(x0 + shift, y0, x1 + shift, y1, band)
print(f"{name}: {len(inside)} pixels inside the plain letters are {letter}; the outlined ones differ by at most {worst}")
print(f"  its outline is {band} (cream at {share} over the panel is {over(cream, share)}); {len(spots)} pixels brighter")
if len(inside) < 100 or worst > 1:
    failed.append(f"{name}: the outlined letters at 0.5 are not the plain letters at 0.5 (worst difference {worst})")
if spots:
    failed.append(f"{name}: brighter spots in the outline: " + "; ".join(spots[:4]))

name, x0, y0, x1, y1, ink, share = HALO
band = most_common(x0, y0, x1, y1, ())
spots = brighter(x0, y0, x1, y1, band)
print(f"{name}: the outline is {band} (expected {over(ink, share)}); {len(spots)} pixels brighter")
if spots:
    failed.append(f"{name}: brighter spots where the letters' outlines meet: " + "; ".join(spots[:4]))
if failed:
    sys.exit("\n".join(failed))

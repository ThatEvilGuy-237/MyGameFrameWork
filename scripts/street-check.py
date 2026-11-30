import sys

LAYOUT = (1280, 720)
PAPER = (0xEF, 0xE6, 0xD2)


def read_ppm(data):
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
    return int(fields[1]), int(fields[2]), data[position + 1:]


class Picture:
    def __init__(self, data):
        self.width, self.height, self.pixels = read_ppm(data)
        self.scale = min(self.width / LAYOUT[0], self.height / LAYOUT[1])

    def at(self, x, y):
        index = (y * self.width + x) * 3
        return tuple(self.pixels[index:index + 3])

    def around(self, spot, reach):
        cx, cy = (int(float(value) * self.scale) for value in spot.split(","))
        return [self.at(x, y) for y in range(cy - reach, cy + reach + 1) for x in range(cx - reach, cx + reach + 1)]


def brightness(pixels):
    return sum(sum(pixel) for pixel in pixels) / (3 * len(pixels))


def in_sign(pixel):
    red = pixel[0] > 70 and pixel[0] > 2 * pixel[1]
    cream = pixel[0] > 180 and pixel[1] > 160 and pixel[2] > 120
    return red or cream


def sign(picture, spot):
    pixels = picture.around(spot, 6)
    share = len([pixel for pixel in pixels if in_sign(pixel)]) / len(pixels)
    print(f"ok: the sign at {spot} glows in its own red and cream on {share:.0%} of the pixels round its middle" if share > 0.8 else f"FAIL: the sign at {spot} is not its red and cream ({share:.0%})")
    return share > 0.8


def label(picture, box):
    x, y, width, height = (float(value) * picture.scale for value in box.split(","))
    pixels = [picture.at(int(px), int(py)) for py in range(int(y) + 2, int(y + height) - 2) for px in range(int(x) + 2, int(x + width) - 2)]
    paper = [pixel for pixel in pixels if max(abs(pixel[i] - PAPER[i]) for i in range(3)) <= 12]
    share = len(paper) / len(pixels)
    print(f"ok: the label over it is paper on {share:.0%} of its slip" if share > 0.6 else f"FAIL: no label slip at {box} ({share:.0%} paper)")
    return share > 0.6


def brighter(picture, lit, plain):
    first = brightness(picture.around(lit, 5))
    second = brightness(picture.around(plain, 5))
    print(f"{'ok' if first > second + 20 else 'FAIL'}: the place under the pointer at {lit} is lit ({first:.0f} of 255) beside one of its row at {plain} ({second:.0f})")
    return first > second + 20


def main():
    picture = Picture(sys.stdin.buffer.read())
    kind = sys.argv[1]
    if kind == "sign":
        passed = sign(picture, sys.argv[2]) and label(picture, sys.argv[3])
    else:
        passed = brighter(picture, sys.argv[2], sys.argv[3])
    return 0 if passed else 1


sys.exit(main())

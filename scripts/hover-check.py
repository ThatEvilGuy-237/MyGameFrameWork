import sys


def read_ppm(data):
    fields = []
    position = 0
    while len(fields) < 4:
        while data[position:position + 1].isspace():
            position += 1
        if data[position:position + 1] == b"#":
            position = data.index(b"\n", position) + 1
            continue
        end = position
        while not data[end:end + 1].isspace():
            end += 1
        fields.append(data[position:end])
        position = end
    if fields[0] != b"P6" or int(fields[3]) != 255:
        sys.exit("expected an 8-bit binary PPM")
    return int(fields[1]), int(fields[2]), data[position + 1:]


def main():
    layout_width, layout_height = (int(value) for value in sys.argv[1].split("x"))
    centre_x, centre_y = (float(value) for value in sys.argv[2].split(","))
    box_width, box_height = (float(value) for value in sys.argv[3].split("x"))
    colour = tuple(int(sys.argv[4][index:index + 2], 16) for index in (0, 2, 4))
    wanted = sys.argv[5]
    name = sys.argv[6]
    width, height, pixels = read_ppm(sys.stdin.buffer.read())
    scale = min(width / layout_width, height / layout_height)
    left = (width - layout_width * scale) / 2
    top = (height - layout_height * scale) / 2
    x0 = int(left + (centre_x - box_width / 2) * scale) + 4
    x1 = int(left + (centre_x + box_width / 2) * scale) - 4
    y0 = int(top + (centre_y - box_height / 2) * scale) + 4
    y1 = int(top + (centre_y + box_height / 2) * scale) - 4
    matched = 0
    for y in range(y0, y1):
        for x in range(x0, x1):
            index = (y * width + x) * 3
            if all(abs(pixels[index + channel] - colour[channel]) <= 12 for channel in range(3)):
                matched += 1
    share = matched / ((x1 - x0) * (y1 - y0))
    print(f"{name}: {share:.0%} of the box from {x0},{y0} to {x1},{y1} in the {width}x{height} picture is #{sys.argv[4]} (game box at {centre_x:.0f},{centre_y:.0f}, scale {scale:.2f}, bars {left:.0f} and {top:.0f})")
    if wanted == "lit" and share < 0.5:
        sys.exit(f"{name}: the hover look is not where the game drew the box")
    if wanted == "unlit" and share > 0.05:
        sys.exit(f"{name}: the box still shows the hover look")


main()

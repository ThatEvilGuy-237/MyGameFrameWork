import math
import struct
import sys
import zlib

SAMPLES = 4


def write_png(path, size, pixels):
    raw = b"".join(b"\x00" + bytes(channel for pixel in row for channel in pixel) for row in pixels)

    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data) & 0xFFFFFFFF)

    header = struct.pack(">IIBBBBB", size, size, 8, 6, 0, 0, 0)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    with open(path, "wb") as file:
        file.write(png)


def render(size, paint):
    rows = []
    for y in range(size):
        row = []
        for x in range(size):
            total = [0.0, 0.0, 0.0, 0.0]
            for sy in range(SAMPLES):
                for sx in range(SAMPLES):
                    u = (x + (sx + 0.5) / SAMPLES) / size
                    v = (y + (sy + 0.5) / SAMPLES) / size
                    r, g, b, a = paint(u, v)
                    total[0] += r * a
                    total[1] += g * a
                    total[2] += b * a
                    total[3] += a
            count = SAMPLES * SAMPLES
            alpha = total[3] / count
            colour = [total[i] / total[3] if total[3] > 0 else 0 for i in range(3)]
            row.append(tuple(int(round(max(0, min(255, c)))) for c in colour) + (int(round(alpha * 255)),))
        rows.append(row)
    return rows


def in_shield(u, v, shrink):
    x = 0.5 + (u - 0.5) / shrink
    y = 0.5 + (v - 0.5) / shrink
    if y < 0.1 or abs(x - 0.5) > 0.38:
        return False
    if y < 0.55:
        return True
    depth = (y - 0.55) / 0.38
    return depth < 1 and abs(x - 0.5) < 0.38 * math.sqrt(1 - depth * depth)


def in_star(u, v, cx, cy, outer, inner):
    angle = math.atan2(v - cy, u - cx) + math.pi / 2
    distance = math.hypot(u - cx, v - cy)
    step = math.pi / 5
    local = ((angle + step) % (2 * step)) - step
    t = abs(local) / step
    edge = 1 / ((1 - t) / outer + t / inner)
    return distance < edge


def emblem(u, v):
    if not in_shield(u, v, 1.0):
        return (0, 0, 0, 0)
    if not in_shield(u, v, 0.86):
        shine = 1.0 - 0.35 * v
        return (236 * shine, 186 * shine, 78 * shine, 1)
    if in_star(u, v, 0.5, 0.47, 0.22, 0.09):
        return (248, 238, 214, 1)
    stripe = 0.92 if int((u + v) * 40) % 2 == 0 else 1.0
    return (152 * stripe * (1.1 - 0.4 * v), 30 * stripe, 44 * stripe, 1)


def frame(u, v):
    size = 96
    x = u * size
    y = v * size
    corner = 7.0
    dx = max(corner - x, x - (size - corner), 0)
    dy = max(corner - y, y - (size - corner), 0)
    if math.hypot(dx, dy) > corner:
        return (0, 0, 0, 0)
    edge = min(x, y, size - x, size - y)
    if edge < 2.5:
        return (34, 22, 16, 1)
    near_x = min(x, size - x)
    near_y = min(y, size - y)
    if near_x < 24 and near_y < 24:
        cx = 12 if x < 48 else size - 12
        cy = 12 if y < 48 else size - 12
        ring = math.hypot(x - cx, y - cy)
        if ring < 3.5:
            return (120, 24, 30, 1)
        if ring < 8.5:
            return (238, 190, 86, 1)
        if ring < 9.8:
            return (90, 64, 30, 1)
    if edge < 12:
        along = y if near_x < near_y else x
        bead = math.hypot((along % 12) - 6, edge - 7.2)
        if bead < 3.0:
            return (250, 214, 120, 1)
        if 4.0 < edge < 10.5:
            return (196, 150, 64, 1)
        return (70, 48, 34, 1)
    if 13.5 < edge < 15.0:
        return (196, 150, 64, 1)
    hatch = 1.14 if (int(x) + int(y)) % 12 < 2 else 1.0
    return (62 * hatch, 44 * hatch, 36 * hatch, 1)


def pool(u, v):
    reach = min(1.0, math.hypot(u - 0.5, v - 0.5) / 0.5)
    fall = 1.0 - reach
    return (255, 255, 255, fall * fall * (3 - 2 * fall))


def in_plate(u, v, inset):
    x = abs(u - 0.5)
    y = abs(v - 0.5)
    half = 0.4 - inset
    return x < half and y < half and x + y < half * 1.6


def sign(u, v):
    if not in_plate(u, v, 0.0):
        for step in range(1, 9):
            if in_plate(u, v, -0.012 * step):
                return (240, 200, 110, 0.5 * (1 - step / 9.0))
        return (240, 200, 110, 0)
    if not in_plate(u, v, 0.03):
        shine = 1.05 - 0.3 * v
        return (226 * shine, 180 * shine, 86 * shine, 1)
    if abs(u - 0.5) < 0.035 and 0.3 < v < 0.62 or abs(u - 0.5) < 0.035 and 0.66 < v < 0.72:
        return (238, 226, 196, 1)
    grain = 0.94 if int(v * 90) % 3 == 0 else 1.0
    return (120 * grain, 28 * grain, 26 * grain, 1)


which = sys.argv[1]
if which == "emblem":
    write_png(sys.argv[2], 256, render(256, emblem))
elif which == "frame":
    write_png(sys.argv[2], 96, render(96, frame))
elif which == "pool":
    write_png(sys.argv[2], 128, render(128, pool))
elif which == "sign":
    write_png(sys.argv[2], 256, render(256, sign))
else:
    sys.exit("use: make_ui.py emblem|frame|pool|sign <file.png>")

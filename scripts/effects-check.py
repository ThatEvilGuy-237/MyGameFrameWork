"""usage: python3 -I effects-check.py <pictures before the number>   what the effects scene of OrbitDemo drew: each effect changes the picture, no two alike, and after Clear it is the first picture again, to the last pixel"""
import subprocess
import sys

NAMES = ["none", "Rage", "Dimension", "Stun", "Heal", "Broken", "Demon", "Ward", "none again"]
LEAST = 0.02


def pixels(path):
    made = subprocess.run(["convert", path, "-depth", "8", "rgb:-"], capture_output=True, check=True).stdout
    return memoryview(made)


def differing(one, two, more_than):
    count = 0
    for at in range(0, len(one), 3):
        if max(abs(one[at] - two[at]), abs(one[at + 1] - two[at + 1]), abs(one[at + 2] - two[at + 2])) > more_than:
            count += 1
    return count


def main():
    shots = [pixels(f"{sys.argv[1]}-{step}.png") for step in range(len(NAMES))]
    total = len(shots[0]) // 3
    bad = 0
    for step in range(1, len(NAMES) - 1):
        share = differing(shots[0], shots[step], 24) / total
        fine = share >= LEAST
        bad += not fine
        print(f"{'ok  ' if fine else 'FAIL'} {NAMES[step]} changes {share * 100:.1f} % of the picture")
        if step > 1:
            other = differing(shots[step - 1], shots[step], 24) / total
            alike = other < LEAST
            bad += alike
            if alike:
                print(f"FAIL {NAMES[step]} looks like {NAMES[step - 1]}")
    left = differing(shots[0], shots[-1], 0)
    bad += left > 0
    print(f"{'ok  ' if left == 0 else 'FAIL'} after Clear {left} of {total} pixels differ from the picture before")
    sys.exit(1 if bad else 0)


main()

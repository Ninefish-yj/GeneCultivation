"""Stage silhouettes drawn at 64 logical pixels. Coordinates use the top-left origin."""
from math import cos, sin, radians
from sprite_art import WHITE


def _ellipse_arc(cx, cy, a, b, rot_deg, start, end, steps=48):
    """Return points along a rotated ellipse arc; angles are in degrees."""
    rot = radians(rot_deg)
    pts = []
    for i in range(steps + 1):
        t = radians(start + (end - start) * i / steps)
        x = a * cos(t)
        y = b * sin(t)
        pts.append((round(cx + x * cos(rot) - y * sin(rot)),
                    round(cy + x * sin(rot) + y * cos(rot))))
    return pts


def embryo(p):
    # A molten star cradled by a violet nebula shell, with a tilted bright orbit.
    cx, cy = 28, 27
    back = _ellipse_arc(cx, cy, 25, 9, -20, 180, 360)
    front = _ellipse_arc(cx, cy, 25, 9, -20, 0, 180)

    # Back half of the orbit, tucked behind the shell.
    p.line('#45218d', 5, *back)
    p.line('#c46bea', 3, *back)
    p.line('#ffc9fb', 1, *back[4:-4])

    # Nebula shell: rim light on the upper-left, deep indigo on the lower-right.
    p.oval('#5e30c4', cx, cy, 20, 20)
    p.oval('#7d45e6', cx - 1, cy - 1, 19, 19)
    p.oval('#c77bff', cx - 2, cy - 2, 17, 17)
    p.oval('#6a37d8', cx, cy, 16, 16)
    p.oval('#3a1d94', cx + 1, cy + 2, 14, 14)
    p.oval('#241257', cx + 1, cy + 2, 11, 11)

    # Crescent rim light and two inner nebula ribbons.
    p.line('#f3b5ff', 2, *[(x - 1, y - 1) for x, y in _ellipse_arc(cx, cy, 17, 17, 0, 185, 292, 18)])
    p.line('#9c63ff', 2, *[(x, y) for x, y in _ellipse_arc(cx, cy, 13, 13, 0, 20, 120, 12)])
    p.line('#ff7be4', 2, *[(x, y) for x, y in _ellipse_arc(cx, cy, 13, 13, 0, 128, 190, 10)])

    # Glowing four-point core star.
    p.poly('#ff79e8', (cx, 8), (cx + 4, 21), (cx + 18, 26), (cx + 4, 31),
           (cx, 45), (cx - 4, 31), (cx - 18, 26), (cx - 4, 21))
    p.poly('#ffd8ff', (cx, 11), (cx + 3, 22), (cx + 13, 26), (cx + 3, 30),
           (cx, 41), (cx - 3, 30), (cx - 13, 26), (cx - 3, 22))
    p.poly(WHITE, (cx, 13), (cx + 2, 23), (cx + 10, 26), (cx + 2, 29),
           (cx, 39), (cx - 2, 29), (cx - 10, 26), (cx - 2, 23))
    p.poly('#ffe6ff', (cx, 20), (cx + 3, 26), (cx, 32), (cx - 3, 26))

    # Front half of the orbit sweeps across the lower shell.
    p.line('#2c176b', 4, *front)
    p.line('#b85ae2', 3, *front)
    p.line('#ffd4fb', 2, *front[2:-2])
    p.line(WHITE, 1, *front[4:13])

    p.star(9, 16, 3, '#ffdb92')
    p.star(47, 8, 3, '#f6a4ff')
    p.star(14, 47, 2, '#c8a8ff')
    p.rect('#f288ff', 51, 23, 2, 2)
    p.rect('#fff1b6', 5, 27, 2, 2)
    p.rect('#9d7dff', 42, 50, 2, 2)


def projection(p):
    # A stepped astral gateway: twin blue pillars, a gold keystone and a bright well.
    # Portal interior (dark frame, cyan gradient, white-hot centre).
    for r, top, bottom, c in [(18, 8, 43, '#15336d'), (16, 10, 42, '#2266af'),
                              (14, 12, 42, '#2b9bd0'), (12, 14, 42, '#103569'),
                              (10, 17, 42, '#2a86bf'), (8, 20, 42, '#134984')]:
        p.oval(c, 29, 26, r, 26 - top)
        p.rect(c, 29 - r, 26, 2 * r + 1, bottom - 25)
    p.poly('#3ec2e4', (29, 18), (35, 30), (39, 45), (19, 45), (23, 30))
    p.poly('#84f5f8', (29, 20), (33, 31), (36, 45), (22, 45), (25, 31))
    p.poly('#d6ffff', (29, 22), (31, 33), (33, 45), (25, 45), (27, 33))
    p.poly(WHITE, (29, 25), (31, 34), (32, 43), (26, 43), (27, 34))
    p.poly('#43cdf0', (29, 28), (32, 34), (29, 40), (26, 34))

    # Arch crown connecting both pillars.
    p.poly('#12315f', (8, 26), (11, 15), (18, 8), (29, 2), (40, 8), (47, 15), (50, 26),
           (43, 26), (40, 18), (34, 13), (29, 10), (24, 13), (18, 18), (15, 26))
    p.poly('#2f6db8', (10, 24), (13, 16), (19, 10), (29, 5), (39, 10), (45, 16), (48, 24),
           (44, 24), (41, 18), (35, 13), (29, 11), (23, 13), (17, 18), (14, 24))
    p.line('#8defee', 1, (14, 16), (19, 10), (29, 5), (39, 10), (44, 16))
    p.line('#b8ffff', 1, (18, 12), (24, 8), (29, 6))

    # Gold keystone.
    p.poly('#5b2a26', (29, 2), (35, 9), (29, 17), (23, 9))
    p.poly('#f4a33c', (29, 4), (33, 9), (29, 14), (25, 9))
    p.poly('#ffe988', (29, 5), (29, 13), (25, 9))
    p.poly('#fffde5', (29, 7), (31, 9), (29, 11), (27, 9))

    # Twin pillars with gold collars and ice-blue faces.
    for x in (8, 42):
        p.rect('#102b58', x, 21, 9, 27)
        p.rect('#2b6bb4', x + 1, 22, 6, 22)
        p.rect('#5fd7f1', x + 1, 22, 3, 19)
        p.rect('#c4ffff', x + 1, 22, 2, 13)
        p.rect('#174486', x + 5, 25, 2, 16)
        for y in (20, 41):
            p.rect('#0d254e', x - 1, y, 11, 6)
            p.rect('#3a85c8', x, y + 1, 9, 4)
            p.rect('#75eef7', x + 1, y + 1, 7, 2)
            p.rect('#e3ffff', x + 1, y + 1, 5, 1)
            p.rect('#f7aa34', x + 8, y + 1, 1, 3)
        p.rect('#1e579b', x + 2, 31, 5, 1)
        p.rect('#1e579b', x + 2, 35, 5, 1)
    p.line('#102b58', 2, (17, 16), (22, 11))
    p.line('#102b58', 2, (41, 16), (36, 11))

    # Three stepped plinth layers.
    for left, y, w, h, top, mid, bright in [
        (15, 46, 29, 5, '#2c71b6', '#45b9d9', '#bafcf6'),
        (11, 50, 37, 5, '#225b9c', '#3aa9cf', '#9bf4f2'),
        (7, 54, 45, 5, '#1b4a87', '#2e8fc0', '#83e6ee'),
    ]:
        p.rect('#0c2148', left, y, w, h)
        p.rect(top, left + 1, y, w - 2, h - 1)
        p.rect(mid, left + 1, y, w - 2, 2)
        p.rect(bright, left + 2, y, max(2, w // 2), 1)
        p.rect('#153c74', left + 1, y + h - 2, w - 2, 1)

    p.star(53, 17, 3, '#a1ffff')
    p.star(5, 31, 3, '#46eefa')
    p.star(48, 41, 2, '#8ff7ff')
    p.rect('#83e4ff', 52, 27, 2, 5)
    p.rect('#47baff', 5, 22, 2, 3)
    p.rect('#d2ffff', 37, 4, 2, 2)


def _canopy(p, clusters):
    # Outline the whole crown first so overlapping lobes keep their pixel separation.
    for cx, cy, rx, ry in clusters:
        p.oval('#4a1c2a', cx, cy, rx + 1, ry + 1)
    for cx, cy, rx, ry in clusters:
        p.oval('#c9521a', cx, cy, rx, ry)
        p.oval('#f58e20', cx - 1, cy - 1, max(1, rx - 2), max(1, ry - 2))
        p.oval('#ffc537', cx - max(2, rx // 3), cy - max(2, ry // 3),
               max(1, rx // 2), max(1, ry // 2))
        p.rect('#ffe66b', cx - rx // 2, cy - ry // 2, max(2, rx // 3), 2)
        p.rect('#fff7ac', cx - rx // 2 - 1, cy - ry // 2, max(1, rx // 4), 1)
        p.rect(WHITE, cx - rx // 2, cy - ry // 2, 2, 1)


def solidified(p):
    # A sunlit floating island: faceted rock, twin streams and a golden world tree.
    # Floating rock underside.
    p.poly('#3c244f', (5, 35), (53, 35), (48, 44), (42, 46), (37, 52), (31, 58),
           (27, 60), (22, 53), (15, 47), (10, 44))
    p.poly('#8f3f49', (7, 36), (21, 37), (25, 55), (16, 47))
    p.poly('#d76f3a', (7, 36), (15, 38), (16, 45), (11, 42))
    p.poly('#b65a42', (20, 38), (34, 38), (29, 56), (25, 55))
    p.poly('#5c3150', (34, 38), (48, 38), (42, 46), (33, 53))
    p.poly('#9a4c48', (37, 39), (45, 38), (40, 44))
    p.rect('#ffbe5c', 21, 39, 2, 5)
    p.rect('#f08a3c', 26, 43, 2, 4)
    p.rect('#7b3d49', 35, 45, 2, 4)

    # Island plateau: dark earth rim, two rings of grass, and a warm top meadow.
    p.oval('#4e293c', 29, 34, 26, 8)
    p.oval('#804b35', 29, 33, 25, 7)
    p.oval('#4b733a', 29, 32, 24, 7)
    p.oval('#a6c93f', 28, 31, 22, 6)
    p.oval('#ffd94e', 28, 30, 17, 4)
    p.line('#d7ee58', 2, (10, 31), (17, 28), (28, 27), (39, 28), (46, 31))
    p.line('#6c9a3a', 2, (11, 35), (21, 37), (37, 37), (45, 35))
    p.rect('#fff59a', 22, 29, 6, 2)
    p.rect('#f4b23d', 35, 31, 4, 2)

    # Waterfall spilling from the left meadow.
    p.poly('#154b6d', (13, 34), (19, 32), (24, 33), (22, 36), (20, 47), (18, 52), (15, 45))
    p.poly('#2aa9c7', (14, 34), (19, 33), (22, 34), (20, 36), (19, 45), (17, 50))
    p.poly('#7deff3', (15, 34), (19, 33), (20, 35), (18, 41), (17, 47), (16, 42))
    p.line(WHITE, 1, (17, 34), (16, 41), (17, 45))
    p.rect('#a6ffff', 18, 36, 1, 4)
    p.rect('#78eff4', 17, 51, 1, 3)
    p.rect('#79e9f6', 13, 43, 1, 3)

    # Tree: an ink silhouette, warm trunk and two lifted branches.
    p.poly('#3b1c2a', (26, 35), (26, 26), (21, 22), (22, 20), (27, 23), (27, 18),
           (31, 18), (31, 24), (39, 21), (40, 23), (34, 26), (33, 35))
    p.poly('#9a4829', (27, 35), (27, 26), (24, 23), (25, 22), (28, 24), (28, 20),
           (30, 20), (30, 34))
    p.line('#f4a33c', 2, (28, 32), (28, 25), (25, 22))
    p.line('#d27a2e', 2, (30, 26), (37, 23))
    p.line('#ffc45c', 1, (27, 30), (27, 25))

    # Canopy lobes kept as distinct clusters so the tree shape survives small sizes.
    _canopy(p, [(14, 20, 7, 5), (44, 20, 7, 5), (21, 20, 6, 4), (37, 20, 6, 4),
                (20, 13, 8, 6), (38, 13, 8, 6), (29, 9, 9, 6)])
    for x, y in [(10, 28), (39, 28), (34, 32), (22, 27), (46, 27)]:
        p.rect('#5e8431', x, y, 3, 2)
        p.rect('#fff48c', x, y - 1, 2, 1)
    for x, y in [(10, 17), (19, 10), (29, 5), (38, 10), (47, 17), (35, 16), (22, 16)]:
        p.rect('#ffdf38', x, y, 2, 2)
    p.rect('#fff9a8', 26, 4, 4, 2)
    p.rect(WHITE, 27, 4, 2, 1)

    # Loose orbiting stones and sparkles.
    p.poly('#5b314a', (4, 39), (10, 40), (9, 45), (5, 43))
    p.rect('#f3ba49', 4, 39, 5, 2)
    p.rect('#e58c42', 51, 24, 3, 2)
    p.poly('#5b314a', (36, 55), (41, 54), (39, 59), (36, 58))
    p.rect('#f0a24d', 36, 55, 4, 1)
    p.star(49, 9, 3, '#ffef99')
    p.star(7, 21, 2, WHITE)
    p.star(38, 4, 2, '#fff3a8')
    p.rect('#f4c54d', 53, 35, 2, 2)
    p.rect('#7fe3f4', 10, 49, 2, 2)

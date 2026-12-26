# -*- coding: utf-8 -*-
"""生成 Pulse 性能小窗专属图标（多尺寸 PNG 内嵌的 Pulse.ico 与预览 icon.png），仅用 Pillow 纯代码绘制。"""
import math
import os
import struct
from PIL import Image, ImageDraw, ImageFont, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
FONT_DIR = r"C:\Windows\Fonts"


def font(name, size):
    return ImageFont.truetype(os.path.join(FONT_DIR, name), max(1, int(round(size))))


def lerp(a, b, t):
    return a + (b - a) * t


def lerp_color(c1, c2, t):
    return tuple(int(round(lerp(c1[i], c2[i], t))) for i in range(len(c1)))


def ring_color(t):
    # mint -> sky -> violet
    if t < 0.5:
        return lerp_color((78, 240, 194, 255), (56, 189, 248, 255), t / 0.5)
    return lerp_color((56, 189, 248, 255), (167, 139, 250, 255), (t - 0.5) / 0.5)


def draw_icon_at(size):
    S = 4  # supersample
    N = size * S
    u = N / 256.0

    # background gradient on full canvas
    bg = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    bg_draw = ImageDraw.Draw(bg)
    pad = 10 * u
    box = [pad, pad, N - pad, N - pad]
    radius = 56 * u

    grad = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    gd = ImageDraw.Draw(grad)
    top = (31, 37, 55)
    bot = (17, 16, 31)
    for y in range(N):
        ty = y / max(1, N - 1)
        # subtle diagonal tint: blend a hint of indigo toward bottom-right
        c = lerp_color(top, bot, ty)
        gd.line([(0, y), (N, y)], fill=c + (255,))
    mask = Image.new("L", (N, N), 0)
    md = ImageDraw.Draw(mask)
    md.rounded_rectangle(box, radius=radius, fill=255)

    # soft shadow
    shadow = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.rounded_rectangle([box[0], box[1] + 4 * u, box[2], box[3] + 4 * u], radius=radius, fill=(0, 0, 0, 130))
    shadow = shadow.filter(ImageFilter.GaussianBlur(6 * u))
    out = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    out.alpha_composite(shadow)
    out.paste(grad, (0, 0), mask)

    # inner rim highlight (top brighter, bottom dimmer)
    rim = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    rd = ImageDraw.Draw(rim)
    rim_box = [pad + 1.2 * u, pad + 1.2 * u, N - pad - 1.2 * u, N - pad - 1.2 * u]
    rd.rounded_rectangle(rim_box, radius=radius - 1.2 * u, outline=(255, 255, 255, 36), width=max(1, int(1.8 * u)))
    rim.putalpha(Image.composite(rim.getchannel("A"), Image.new("L", (N, N), 0), mask))
    # fade rim by y using gradient alpha
    ralpha = rim.getchannel("A")
    ral = ralpha.load()
    for y in range(int(pad), int(N - pad)):
        factor = max(0.04, 1.0 - (y - pad) / (N - 2 * pad) * 0.96)
        for x in range(int(pad), int(N - pad)):
            v = ral[x, y]
            if v:
                ral[x, y] = int(v * factor)
    rim.putalpha(ralpha)
    out.alpha_composite(rim)

    # faint ambient radial glow behind wave
    glow_bg = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    gbd = ImageDraw.Draw(glow_bg)
    gbd.ellipse([60 * u, 56 * u, 196 * u, 192 * u], fill=(56, 189, 248, 46))
    glow_bg = glow_bg.filter(ImageFilter.GaussianBlur(24 * u))
    out.alpha_composite(glow_bg)

    # gauge ring
    ring_layer = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    rld = ImageDraw.Draw(ring_layer)
    rb = [40 * u, 40 * u, 216 * u, 216 * u]
    rw = (15.0 if size <= 24 else 12.5) * u
    start_deg = 135.0
    sweep_total = 270.0
    active_sweep = 216.0  # 80%
    # track
    rld.arc(rb, start=start_deg, end=start_deg + sweep_total, fill=(255, 255, 255, 26), width=int(round(rw)))
    steps = 160
    for i in range(steps):
        t0 = i / steps
        t1 = (i + 1.35) / steps
        a0 = start_deg + active_sweep * t0
        a1 = start_deg + active_sweep * min(1.0, t1)
        col = ring_color(active_sweep / sweep_total * t0)
        rld.arc(rb, start=a0, end=a1, fill=col, width=int(round(rw)))

    # soft glow of active ring
    ring_glow = ring_layer.filter(ImageFilter.GaussianBlur(5 * u))
    out.alpha_composite(ring_glow)
    out.alpha_composite(ring_layer)

    # glowing tip dot at end of arc
    end_rad = math.radians(start_deg + active_sweep)
    cx, cy, rr = 128 * u, 128 * u, (128 - 40) * u
    tx, ty = cx + rr * math.cos(end_rad), cy + rr * math.sin(end_rad)
    tip_r = (7.0 if size <= 32 else 6.2) * u
    tip_glow = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    tgd = ImageDraw.Draw(tip_glow)
    tgd.ellipse([tx - tip_r * 1.8, ty - tip_r * 1.8, tx + tip_r * 1.8, ty + tip_r * 1.8], fill=(167, 139, 250, 180))
    tip_glow = tip_glow.filter(ImageFilter.GaussianBlur(4 * u))
    out.alpha_composite(tip_glow)
    ImageDraw.Draw(out).ellipse([tx - tip_r, ty - tip_r, tx + tip_r, ty + tip_r], fill=(238, 232, 255, 255))

    # pulse waveform in center
    if size <= 24:
        pts = [(66, 130), (94, 130), (112, 96), (132, 158), (150, 116), (164, 130), (190, 130)]
        lw = 14.0
    else:
        pts = [(58, 132), (86, 132), (101, 105), (118, 157), (136, 91), (153, 143), (166, 124), (180, 132), (198, 132)]
        lw = 11.0
    pts_px = [(x * u, y * u) for (x, y) in pts]
    wpx = max(2, int(round(lw * u)))

    wave_glow = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    wgd = ImageDraw.Draw(wave_glow)
    wgd.line(pts_px, fill=(78, 240, 194, 210), width=wpx + int(4 * u), joint="curve")
    wave_glow = wave_glow.filter(ImageFilter.GaussianBlur(6 * u))
    out.alpha_composite(wave_glow)

    wd = ImageDraw.Draw(out)
    wd.line(pts_px, fill=(244, 253, 255, 255), width=wpx, joint="curve")
    r_end = wpx / 2.0
    for px, py in (pts_px[0], pts_px[-1]):
        wd.ellipse([px - r_end, py - r_end, px + r_end, py + r_end], fill=(244, 253, 255, 255))

    return out.resize((size, size), Image.Resampling.LANCZOS)


def write_ico(path, images):
    # images: list of (size, PIL.Image RGBA)
    entries = []
    blobs = []
    offset = 6 + 16 * len(images)
    import io
    for size, im in images:
        buf = io.BytesIO()
        im.save(buf, format="PNG")
        data = buf.getvalue()
        b = size if size < 256 else 0
        entries.append(struct.pack("<BBBBHHII", b, b, 0, 0, 1, 32, len(data), offset))
        blobs.append(data)
        offset += len(data)
    with open(path, "wb") as f:
        f.write(struct.pack("<HHH", 0, 1, len(images)))
        for e in entries:
            f.write(e)
        for b in blobs:
            f.write(b)


if __name__ == "__main__":
    sizes = [256, 128, 64, 48, 32, 24, 16]
    imgs = [(s, draw_icon_at(s)) for s in sizes]
    write_ico(os.path.join(HERE, "Pulse.ico"), imgs)
    imgs[0][1].save(os.path.join(HERE, "icon.png"))
    print("Generated Pulse.ico and icon.png")
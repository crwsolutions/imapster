import sys
from PIL import Image
from collections import Counter

def analyze(path):
    im = Image.open(path)
    im = im.convert("RGBA")
    w, h = im.size
    px = im.load()
    total = w * h
    white = nearwhite = colored = dark = 0
    sumr = sumg = sumb = 0
    hist = Counter()
    for y in range(h):
        for x in range(w):
            R, G, B, A = px[x, y]
            sumr += R; sumg += G; sumb += B
            mn = min(R, G, B); mx = max(R, G, B)
            sat = mx - mn; lum = (R + G + B) / 3
            if mn >= 245: white += 1
            elif mn >= 200: nearwhite += 1
            if sat > 40 and lum < 245: colored += 1
            if lum < 100: dark += 1
            hist[(R // 32, G // 32, B // 32)] += 1
    print(f"\n=== {path.split('/')[-1] or path} : {w}x{h} mode={Image.open(path).mode} ===")
    print(f"  avg RGB = ({sumr/total:.1f}, {sumg/total:.1f}, {sumb/total:.1f})")
    print(f"  pureWhite: {white*100/total:.1f}%  nearWhite: {nearwhite*100/total:.1f}%  colored(sat>40): {colored*100/total:.1f}%  dark: {dark*100/total:.1f}%")
    print("  top colors:")
    for (r, g, b), c in hist.most_common(8):
        print(f"    rgb({r*32},{g*32},{b*32}) : {c} px ({c*100/total:.1f}%)")
    verdict = "COLORFUL -> real logo" if colored*100/total > 20 else ("MOSTLY WHITE -> placeholder/[OBJ]" if white*100/total > 70 else "mixed")
    print(f"  VERDICT: {verdict}")
    # ascii art (downsample to 32x16)
    small = im.resize((32, 16))
    sp = small.load()
    print("  ascii (32x16, #=dark, .=light, o=colored):")
    for y in range(16):
        row = ""
        for x in range(32):
            R, G, B, A = sp[x, y]
            mn = min(R, G, B); mx = max(R, G, B)
            if mx - mn > 40 and (R+G+B)/3 < 245: row += "o"
            elif (R+G+B)/3 < 128: row += "#"
            else: row += "."
        print("   " + row)

for p in sys.argv[1:]:
    try:
        analyze(p)
    except Exception as e:
        print(f"{p}: ERROR {e}")

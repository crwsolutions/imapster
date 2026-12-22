import sys
from PIL import Image

def dump(path, label):
    print(f"\n===== {label} : {path} =====")
    try:
        im = Image.open(path)
    except Exception as e:
        print(f"  OPEN ERROR: {e}")
        return
    print(f"  format={im.format} size={im.size} mode={im.mode}")
    print(f"  info keys: {list(im.info.keys())}")
    if im.mode in ("P", "PA"):
        pal = im.getpalette()
        # show first 16 palette entries
        entries = [(pal[i], pal[i+1], pal[i+2]) for i in range(0, min(len(pal), 48), 3)]
        print(f"  palette (first 16): {entries}")
    # raw pixels in original mode
    raw = im.load()
    w, h = im.size
    print(f"  raw pixel sample (corner, center):")
    for (x, y, name) in [(0,0,"TL"),(w-1,0,"TR"),(0,h-1,"BL"),(w-1,h-1,"BR"),(w//2,h//2,"C")]:
        print(f"    {name}({x},{y}) = {raw[x,y]}")
    # convert to RGBA and report alpha stats
    rgba = im.convert("RGBA")
    px = rgba.load()
    total = w*h
    alpha_vals = {}
    opaque_black = opaque_white = transparent = 0
    sumr=sumg=sumb=0
    for y in range(h):
        for x in range(w):
            R,G,B,A = px[x,y]
            sumr+=R;sumg+=G;sumb+=B
            alpha_vals[A] = alpha_vals.get(A,0)+1
            if A==255 and R<20 and G<20 and B<20: opaque_black+=1
            if A==255 and R>235 and G>235 and B>235: opaque_white+=1
            if A==0: transparent+=1
    print(f"  alpha histogram: {dict(sorted(alpha_vals.items()))}")
    print(f"  opaqueBlack={opaque_black} ({opaque_black*100/total:.1f}%)  opaqueWhite={opaque_white} ({opaque_white*100/total:.1f}%)  fullyTransparent={transparent} ({transparent*100/total:.1f}%)")
    print(f"  avg RGBA = ({sumr/total:.1f},{sumg/total:.1f},{sumb/total:.1f},-)")
    # composite over white
    bg = Image.new("RGBA", (w,h), (255,255,255,255))
    comp = Image.alpha_composite(bg, rgba).convert("RGB")
    out = path + ".onwhite.png"
    comp.save(out)
    cp = comp.load()
    cw = sum(1 for y in range(h) for x in range(w) if cp[x,y]==(255,255,255))
    print(f"  composited-over-white: {cw*100/total:.1f}% white -> saved {out}")
    # ascii of composited
    small = comp.resize((32,16)); sp = small.load()
    print("  ascii composited (32x16, #=dark, .=white, o=colored):")
    for y in range(16):
        row=""
        for x in range(32):
            R,G,B = sp[x,y]
            if max(R,G,B)-min(R,G,B) > 40: row+="o"
            elif (R+G+B)/3 < 128: row+="#"
            else: row+="."
        print("   "+row)

for i,p in enumerate(sys.argv[1:]):
    dump(p, sys.argv[i+1] if len(sys.argv)>i+1 else f"img{i}")

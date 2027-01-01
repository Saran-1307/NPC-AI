"""Draw the original Willowbrook pixel tiles and character sheets. Requires Pillow."""
from pathlib import Path
from random import Random
from PIL import Image, ImageDraw

out = Path(__file__).resolve().parents[1] / "Assets/Resources/Willow"
out.mkdir(exist_ok=True, parents=True)
rng = Random(47234)
rand, pick = rng.randint, rng.choice
world = Image.new("RGBA", (480, 320), "#87c661")
draw = ImageDraw.Draw(world)


def box(x, y, w, h, color):
    draw.rectangle((x, y, x+w-1, y+h-1), "#" + color)


def oval(x, y, rx, ry, color):
    draw.ellipse((x-rx, y-ry, x+rx, y+ry), "#" + color)


def line(x, y, a, b, color, width=1):
    draw.line((x, y, a, b), "#" + color, width)


def poly(points, color):
    draw.polygon(points, "#" + color)


ink, dark, wood, bark, light = "442f36", "713e33", "ab5c34", "d68648", "ffcb74"
sand, sun, dust = "f2c578", "ffda8a", "d99d5e"
leaf = "247452"


def plank(x, y, w, h):
    box(x-1, y-1, w+2, h+2, ink)
    box(x, y, w, h, wood)
    box(x, y, w-1, h-1, bark)
    box(x, y, w, 1, light)
    for _ in range(w//5):
        box(x+rand(0, w-3), y+rand(1, h-1), 3, 1, wood)


def fence(x, y, n):
    for i in range(n):
        oval(x+i*14+8, y, 10, 3, "559e51")
        plank(x+i*14, y-10, 14, 3)
        plank(x+i*14, y-5, 14, 2)
    for i in range(n+1):
        a = x+i*14
        plank(a-2, y-13, 5, 14)
        box(a-2, y-11, 1, 11, light)
        box(a, y-9, 1, 1, dark)


def flowers(x, y, n, spread):
    for _ in range(n):
        a, b = x+rand(-spread, spread), y+rand(-spread//2, spread//2)
        c = pick(["fff4bf", "fff4bf", "ff8c76", "ffd44e", "ffbdc1"])
        box(a, b, 1, 4, leaf)
        box(a-1, b+2, 3, 1, "48974d")
        box(a-1, b, 3, 1, c)
        box(a, b-1, 1, 3, c)
        box(a, b, 1, 1, "e4823f")


def stone(x, y, r):
    oval(x+1, y+1, r+1, r//2+1, "508457")
    oval(x, y-1, r, r//2+1, "626374")
    oval(x-1, y-2, r-1, r//2, "a3a4a0")
    box(x-r+2, y-r//2-2, r, 1, "e4dbb8")


def foliage(x, y, r, palette):
    # Overlap small leaf clusters with the bright side facing the morning sun.
    a, b, c, e, f = palette
    clusters = [(x, y, r*4//5)]
    for i in range(14):
        u, v = rand(-r, r), rand(-r, r)
        if u*u+v*v < r*r:
            clusters.append((x+u*3//4, y+v*3//4, r//2))
    for u,v,s in clusters:
        oval(u, v, s+1, s+1, a)
    for u,v,s in clusters:
        oval(u, v-1, s, s, b)
    for u,v,s in sorted(clusters, key=lambda k: -k[1]):
        oval(u-1, v-s//3, s-1, s*3//4, c)
        oval(u-s//4, v-s//2, s*3//4, s//2, e)
        for i in range(s*2):
            dx, dy = rand(-s, s), rand(-s, s)
            if dx*dx+dy*dy > s*s:
                continue
            shade = pick([e, f, f]) if dy < -s//2 else pick([b,c,e])
            box(u+dx-1, v+dy, 3, 1, shade)
            box(u+dx, v+dy-1, 2, 1, shade)


greens = [
    ("1c5447", "206749", "338551", "59ab48", "a4ce50"),
    ("1c5145", "276d47", "499443", "79bb43", "b8dc50"),
    ("163e41", "175649", "24785a", "3e9e58", "79bf56"),
]


def tree(x, y, k=None):
    p = greens[rand(0, 2) if k is None else k]
    oval(x+4, y-1, 21, 6, "579d50")
    oval(x, y-2, 14, 5, "3e854b")
    for h, c in [(8, ink), (6, dark), (3, wood)]:
        line(x-h//2, y-20, x-h, y-1, c, h)
        line(x, y-20, x+h, y-1, c, h)
    box(x-5, y-16, 2, 12, bark)
    foliage(x, y-30, 21, p)
    foliage(x-12, y-26, 11, p)
    foliage(x+12, y-29, 12, p)
    foliage(x-3, y-45, 16, p)
    if k == 1:
        for i in range(8):
            a, b = x+rand(-17, 16), y+rand(-39, -19)
            oval(a, b, 2, 2, "cf4236")
            box(a-1, b-1, 2, 1, "ff9b50")
            box(a, b-3, 1, 1, dark)


def bush(x, y, size=9):
    oval(x+1, y, size+2, 3, "539449")
    foliage(x, y-size+1, size, pick(greens))


def barrel(x, y):
    oval(x+2, y, 9, 3, "926143")
    box(x-6, y-12, 13, 13, ink)
    box(x-7, y-10, 15, 9, ink)
    box(x-6, y-11, 13, 10, wood)
    for k in [-5, -2, 1, 4]:
        box(x+k, y-11, 2, 11, bark if k<3 else dark)
    for k in [-9,-4]:
        box(x-6, y+k, 13, 2, "47404b")
        box(x-5, y+k, 8, 1, "aaa090")
    oval(x, y-12, 6, 2, ink)
    oval(x, y-12, 5, 1, bark)


def sign(x, y):
    oval(x, y, 7, 2, "669f48")
    plank(x-1, y-20, 3, 20)
    for a, b, d in [(x-9, y-18, 1),(x-11, y-11,-1)]:
        plank(a, b, 20, 5)
        mid = a+10
        line(mid-4*d,b+2,mid+4*d,b+2,dark)
        line(mid+2*d,b,mid+4*d,b+2,dark)
        line(mid+2*d,b+4,mid+4*d,b+2,dark)


# Ground, tracks, patches of grass and pebbles
for i in range(1700):
    oval(rand(0,480), rand(0,320), rand(2,14), rand(1,7),
         pick(["81c35c","8dca60","98ce60","7cbe5a"]))
for i in range(3900):
    x, y = rand(0,479), rand(0,319)
    c = pick(["a8db66", "b6dc67", "66b256", "5bab56", "78b756"])
    box(x, y, rand(1,4), 1, c)
    if i%4 == 0:
        box(x, y-1, 1, 1, c)
        box(x+2, y-2, 1, 2, c)

paths = [(-10,155,498,155,17),(105,100,105,253,15),(105,253,334,253,14),
         (334,106,334,253,15),(218,-5,218,155,12),(235,253,235,330,12)]
for extra, col in [(4,"a9c45e"),(2,"c8af59"),(1,dust),(-1,sand)]:
    for x,y,u,v,r in paths:
        size = r + extra
        line(x,y,u,v,col,size*2)
        oval(x,y,size,size,col)
        oval(u,v,size,size,col)
        for j in range(0,(u-x)+(v-y),4):
            a,b = (x+j,y) if u>x else (x,y+j)
            oval(a,b,size+rand(-2,1),size+rand(-2,1),col)
for i in range(3300):
    x,y = rand(0,479),rand(0,319)
    if world.getpixel((x,y))[:3] == (242,197,120):
        box(x,y,rand(1,5),1,pick(["eab46b","ffd685","f6cc79","e7b067"]))
        if i%17==0:
            box(x,y,3,2,dust)
            box(x,y,2,1,sun)

# Stream with stepped banks, highlights and lily pads
def bank(y):
    return 417 + (abs(y-146)//16)*2 - max(0, (y-208)//6)


for y in range(320):
    a = bank(y)
    for w, col in [(24,"57984e"),(22,"815438"),(20,"bd793f"),(19,"39575b"),
                   (18,"319eb3"),(16,"5cd5c9"),(14,"44bfca"),(10,"3ab0c3")]:
        box(a-w,y,2*w,1,col)
    box(a+rand(-15,12),y,rand(1,5),1,pick(["70dfce","269eba","4bc7cd"]))
    if y%6 == 0:
        box(a-22,y,4,1,"e1974b")
        box(a+18,y,4,1,"e1974b")
for y in [21,65,73,99,230,264,283]:
    x = bank(y)+rand(-10,10)
    oval(x,y+1,4,2,"26777a")
    oval(x,y,4,2,"6fb947")
    box(x-2,y-1,5,1,"b8db58")
    box(x+2,y,3,1,"44bfca")
    if y%3==0:
        box(x-1,y-2,3,2,"ffe2d5")

for x in range(386,452,6):
    plank(x,134,5,43)
    box(x,136,1,38,"e7a357")
    for i in range(4):
        box(x+rand(1,4),rand(139,165),1,rand(2,9),wood)
for y in [136,179]:
    plank(386,y-6,66,4)
    for x in [387,409,430,451]:
        plank(x-2,y-10,5,12)
        box(x-2,y-9,5,2,light)

for i in range(2):
    for x in range(-5,504,32):
        if 195 < x < 242 or 399 < x < 450:
            continue
        tree(x+rand(-5,5), rand(4,17)+i*27, 2 if not i else rand(0,1))
for x,y,k in [(21,81,2),(9,124,1),(169,82,0),(265,68,2),(385,71,0),
              (470,76,1),(481,113,0),(26,230,0),(8,254,2),(68,275,1),
              (465,228,2),(482,253,0)]:
    tree(x,y,k)
for x,y,n in [(138,111,3),(249,106,3),(26,200,4),(142,205,3),(265,205,3),
              (124,290,5),(279,292,5),(361,212,2)]:
    fence(x,y,n)
for i in range(33):
    x,y = pick([(rand(10,85),rand(180,295)),(rand(131,198),rand(50,120)),
                (rand(243,288),rand(61,119)),(rand(132,303),rand(194,225)),
                (rand(360,383),rand(211,300)),(rand(110,195),rand(277,313))])
    if i%2:
        bush(x,y,rand(5,10))
    else:
        stone(x,y,rand(3,6))
    flowers(x+8,y+4,6,9)
for x,y in [(28,127),(68,120),(171,125),(249,116),(383,119),(465,117),(30,184),
            (152,189),(180,230),(284,218),(365,195),(458,203),(327,281),(187,285)]:
    flowers(x,y,13,12)
sign(145,133)
sign(364,133)
sign(207,280)


def cottage(x,y):
    oval(x+3,y,54,8,"619744")
    box(x-46,y-52,93,53,ink)
    box(x-44,y-51,89,48,"f0ad65")
    for v in range(y-44,y-2,6):
        box(x-44,v,89,5,"ffe09c")
    for u in [x-45,x-15,x+12,x+40]:
        plank(u,y-45,5,43)
        box(u,y-45,2,43,dark)
    for i in range(10):
        box(x-45+i*9,y-6,8,5,"917169")
        box(x-45+i*9,y-6,7,2,"c79c76")
    for u in (x-31,x+29):
        box(u-9,y-31,19,20,dark)
        box(u-7,y-29,15,15,"504059")
        for i in (u-6,u+1):
            box(i,y-27,5,5,"ffb145")
            box(i,y-20,5,5,"f78236")
            box(i,y-27,4,2,"ffef94")
        plank(u-11,y-12,23,4)
        flowers(u,y-13,14,7)
    oval(x,y-23,11,12,ink)
    box(x-11,y-23,23,23,ink)
    oval(x,y-22,9,10,wood)
    for i in range(-9,10,4):
        box(x+i,y-24,3,23,bark)
    box(x-5,y-26,11,9,dark)
    box(x-4,y-25,9,7,"303846")
    box(x-3,y-24,6,2,"ffcb63")
    oval(x+6,y-10,1,1,"ffe27d")
    plank(x-13,y-2,27,3)
    plank(x-16,y+2,33,3)
    # Brick chimney
    box(x+23,y-94,14,36,ink)
    for j in range(7):
        box(x+24,y-91+j*4,12,3,"bd6347")
        box(x+26+j%2*5,y-91+j*4,1,3,dark)
    plank(x+21,y-94,18,4)
    # Clay roof, rows of staggered curved tiles
    poly([(x-56,y-38),(x-34,y-80),(x+34,y-80),(x+56,y-38)],ink)
    for row in range(6):
        a,b = x-32-row*4,y-78+row*6
        for i in range(a,x+32+row*4,8):
            oval(i+3,b+4,4,4,"862f30")
            oval(i+3,b+3,3,4,pick(["cb4430","db5030","e76036"]))
            box(i,b,7,3,"ee6639")
            box(i+1,b,4,1,"ff9651")
            box(i+1,b+3,2,2,"f9773d")
    plank(x-54,y-40,109,4)
    plank(x-35,y-81,70,3)
    poly([(x-24,y-38),(x,y-63),(x+24,y-38)],dark)
    poly([(x-17,y-37),(x,y-55),(x+17,y-37)],"ffda8d")
    for i in [-1,1]:
        line(x,y-64,x+23*i,y-40,ink,6)
        line(x,y-64,x+23*i,y-40,bark,4)
        line(x,y-66,x+23*i,y-42,light,1)
    oval(x,y-44,6,6,dark)
    oval(x,y-44,4,4,"544052")
    line(x,y-48,x,y-40,bark)
    line(x-4,y-44,x+4,y-44,bark)
    for i in [-1,1]:
        bush(x+i*44,y+1)
        flowers(x+i*41,y+4,11,7)


def apple(x,y):
    oval(x,y,3,3,ink)
    oval(x,y,2,2,"cf3230")
    box(x-2,y-1,4,2,"ff5333")
    box(x-1,y-2,1,1,"ffe484")
    box(x,y-4,1,2,dark)
    box(x+1,y-4,2,1,"76b43f")


def stall(x,y):
    oval(x+3,y,53,7,"609548")
    for u in [x-39,x+34]:
        plank(u,y-54,6,55)
        box(u,y-52,2,50,dark)
    box(x-33,y-41,67,25,"562f32")
    plank(x-33,y-27,67,2)
    for i in range(3):
        plank(x-39,y-17+i*6,79,5)
    plank(x-43,y-20,87,5)
    for u in [x-38,x+33]:
        plank(u,y-17,5,18)
    for u in [-30,-21,19,28]:
        apple(x+u,y-25)
        apple(x+u+4,y-21)
    for i in range(9):
        a = x-45+i*10
        c,d,e = ("ea4840","ad3339","ff8050") if i%2==0 else ("fff1c9","e9b378","fff9db")
        shift = (4-i)*2
        poly([(a+shift,y-66),(a+shift+9,y-66),(a+10,y-51),(a,y-51)],c)
        box(a,y-52,10,3,e)
        oval(a+5,y-47,5,6,ink)
        oval(a+5,y-48,5,5,d)
        oval(a+5,y-49,4,4,c)
    # Market keeper
    oval(x,y-33,9,9,ink)
    box(x-8,y-35,17,13,"fff3c9")
    oval(x,y-32,7,7,"e79b61")
    box(x-7,y-37,15,4,"ffe4bc")
    box(x-10,y-38,21,3,"b95132")
    box(x-7,y-40,15,3,"ffbe57")
    for u in [x-4,x+3]:
        box(u,y-33,2,3,ink)
        box(u-1,y-28,4,2,"fff3d2")
        box(u-1,y-23,4,3,"ffbb73")
    plank(x-39,y-69,79,3)
    plank(x-13,y-77,27,14)
    apple(x,y-69)
    barrel(x+49,y+2)
    for i in range(2):
        plank(x-52+i*8,y-10+i*4,15,10)
        apple(x-44+i*8,y-12+i*4)


def well(x,y):
    oval(x,y+1,25,6,"649847")
    oval(x,y-4,17,8,"494554")
    box(x-17,y-16,35,13,"494554")
    for i in range(2):
        for j in range(5):
            a,b=x-16+j*7,y-13+i*6-abs(2-j)
            box(a,b,6,5,"8a8790")
            box(a,b,6,2,"ccc1a1")
    oval(x,y-16,18,6,"ded1a9")
    oval(x,y-16,15,4,"413c50")
    oval(x,y-15,13,2,"318799")
    for u in [x-15,x+12]:
        plank(u,y-42,4,29)
    plank(x-18,y-31,38,3)
    line(x+4,y-28,x+4,y-16,light)
    for i in range(4):
        plank(x-14-3*i,y-49+4*i,29+6*i,4)
    barrel(x-19,y+2)


cottage(105,106)
stall(334,110)
well(215,225)
barrel(40,110)
barrel(52,113)
for x in range(-5,508,34):
    if 201 < x < 270 or 392 < x < 446:
        continue
    tree(x+rand(-5,5),rand(328,352),rand(0,2))
for x in [17,89,146,173,292,368,470]:
    bush(x,323,rand(11,16))
world.save(out / "Village.png")


def sprite(x,y,rows,colors):
    for j,row in enumerate(rows.strip().splitlines()):
        for i,char in enumerate(row.strip()):
            if char != ".":
                box(x+i,y+j,1,1,colors[char])


def character(name, hair, clothes, scarf, hat):
    global draw
    sheet = Image.new("RGBA",(32*8,32))
    draw = ImageDraw.Draw(sheet)
    colors = dict(zip("hHjcsStaA",hair+clothes+scarf))
    colors.update({"#":"2c202e","o":"dd8354","p":"ffbd79","P":"ffda96","r":"ef8654",
                   "w":"fff6c8","b":"673740","B":"b66337","g":"ffce57"})
    for f in range(8):
        x = 32*f+5
        y = [0,1,-1,0,-1,1,0,4][f]
        if f == 7:
            box(x+3,28,16,4,colors["#"])
            box(x+4,29,14,2,"ad5d3c")
        else:
            for a,b in [(5, int(f==2)),(12,int(f==4))]:
                sprite(x+a,26-b*2,"""
                #bbb#
                #bbb#
                #BBB##
                #Bbb##
                ######
                """,colors)
        sprite(x+2,17+y,"""
        ...#############..
        ..#ccssSSSsccccc#.
        .#ccsssssScsscccc#
        .#csssssstssscc#c#
        #ccscsssstssssc#c#
        #ccscsststssssc#c#
        #ccscbbbbggbbbc#c#
        #op#cccccggcccc#p#
        #pp#cscsscssscc#p#
        .##ccccccsccccc##.
        ...#############..
        """,colors)
        sprite(x,3+y,"""
        ......##########......
        ....##HHHHjjjjHH##....
        ...#HHHjjjjjHHHHHh#...
        ..#HHjjHHHHHHHHHHhh#..
        ..#HHHHHHHHHhHHHhhh#..
        .#HHHHHHHhhhhoHHhhh#..
        .#HHHHhhooooooohhhh#..
        .#HHhhhoPPPPPPPPohh#..
        .#hhhhoPPPPPPPPPPoh#..
        .#hhhhoPPP##PPP##Ph#..
        .#hohhoPPP##PPP##Pp#..
        ..#ophoPPp##PPP##pp#..
        ..##phpprrppppppprr#..
        ...#hhhopppppppppp#...
        ....##hhoooooooo##....
        .....##aaaaAAAAaa#....
        ....#AAaAAAaaaaa#.....
        ...#Aaa##aaaaaa#......
        ...#a##..######.......
        ....#.................
        """,colors)
        if hat:
            sprite(x,1+y,"""
            ........######........
            ......##SSSSss###.....
            ....##SSSSSssssss#....
            ...#SSSssssssssscc#...
            ..#SSsssssssscccccc#..
            .#sssssccccccccc####..
            .#scccc#########ggg##.
            .#c####bbbbbbbbbggbb#.
            ..#b#####ccccccccccc##
            ...#cSSSSSSsssssssscc#
            ....#################.
            """,colors)
            box(x+2,y+3,2,5,"ffe67d")
            box(x+3,y+1,2,3,"fff5ad")
        else:
            oval(x+6,7+y,5,5,colors["#"])
            oval(x+6,7+y,4,4,colors["H"])
            box(x+4,y+4,4,2,colors["j"])
            box(x+3,y+9,6,2,colors["A"])
        if f in (5,6):
            box(x+14,y+18,5,5,colors["#"])
            box(x+15,y+19,3,3,"ffbf73")
            if f==5:
                oval(x+18,y+17,3,3,ink)
                oval(x+18,y+17,2,2,"f6a22b")
                box(x+17,y+16,2,2,"fff7aa")
            else:
                apple(x+15,y+17)
        if f==7:
            for a in (10,15):
                box(x+a,y+12,2,3,"ffda96")
                box(x+a,y+14,3,1,colors["#"])
    sheet.save(out / (name+".png"))


character("Pip",["663336","a64b2d","ff9042"],["155061","16797c","47b096","9ad9a7"],["c24629","ff8c2c"],True)
character("Mira",["763041","cd4740","ff8a53"],["522e66","8a4c9a","e780ab","fbbabc"],["ffaf30","ffe07d"],False)
character("Ash",["4c3b42","7c5250","c48a61"],["3a325e","4756a3","718bea","91dbfc"],["e0982a","ffdf69"],True)
village_dir = out
out = out.parents[2] / "Packages/com.reinforce.townfolk2d/Runtime/Resources/Townfolk2D"
out.mkdir(parents=True, exist_ok=True)
character("Placeholder",["58333d","954229","d8873a"],["214e4c","298967","75c26c","80dc96"],["c24629","ff8c2c"],True)
out = village_dir

icons=Image.new("RGBA",(16*8,16))
draw=ImageDraw.Draw(icons)
for i in range(3):
    oval(7,8,6-i,6-i,["9d4a26","ffd551","d77c21"][i])
box(5,4,5,2,"ffca35")
box(6,6,3,6,"ffcb44")
box(3,3,4,2,"fff6b0")
oval(23,9,6,6,"962936")
oval(23,8,5,5,"df3936")
oval(22,7,4,3,"ff6240")
box(20,6,2,2,"fff2ad")
box(23,1,2,4,ink)
box(25,1,5,2,"81cf51")
box(25,3,3,1,"429659")
for x,y in [(36,11),(44,4)]:
    oval(x,y,3,3,"478c6e")
    oval(x,y-1,3,3,"82e2ac")
    box(x-1,y-2,3,3,"296254")
box(36,3,3,2,"b2eeb9")
box(35,5,2,2,"b2eeb9")
box(41,11,3,2,"b2eeb9")
box(44,8,2,3,"b2eeb9")
box(50,6,12,8,"b3703c")
box(52,6,8,5,"463544")
box(49,10,14,2,"f0b459")
for i in range(5):
    box(49+3*i,3,3,4,"ff6756" if i%2==0 else "ffe9c5")
    box(49+3*i,7,3,1,"c74239" if i%2==0 else "e7a870")
box(50,2,13,1,"ffc16c")
oval(71,7,6,6,"d89433")
oval(71,6,6,6,"ffe083")
# Cut out the crescent
draw.ellipse((70,-2,80,8),fill=(0,0,0,0))
box(76,1,1,5,"fff6bf")
box(74,3,5,1,"fff6bf")
for x,y in [(87,7),(88,6),(89,5),(90,4),(91,3)]:
    box(x,y,3,3,"85dd96")
box(86,6,2,7,"64be88")
box(81,4,4,3,"bdea79")
box(83,6,4,3,"80d776")
box(82,11,12,2,"ffbb61")
box(84,13,8,3,"cf7640")
for x in [98,105]:
    oval(x+3,8,4,4,"53937a")
    oval(x+3,7,3,3,"9aeaae")
box(100,6,10,2,"9aeaae")
box(113,6,14,6,"a65132")
box(114,7,12,3,"db8b40")
box(116,6,3,3,"ffe4a5")
icons.save(out/"Icons.png")

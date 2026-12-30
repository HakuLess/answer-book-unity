#!/usr/bin/env python3
import os, json, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = "/Users/bytedance/WorkSpace/CodeSpace/ByteDance/pico-assistant/answer-book-unity"
OUT = os.path.join(ROOT, "Assets/Resources/AnswerBook")
ART = os.path.join(ROOT, "Assets/Art")
os.makedirs(os.path.join(OUT, "pages"), exist_ok=True)
os.makedirs(ART, exist_ok=True)

FONT_HEAD = "/System/Library/Fonts/STHeiti Medium.ttc"
FONT_BODY = "/System/Library/Fonts/Hiragino Sans GB.ttc"

ANSWERS = [
("答案就在你心里，只是你还没肯听。","静下来，第一直觉就是方向","内心"),
("去成为那个你想遇见的人。","今天适合把期待放回自己身上","成长"),
("别再等了，风已经吹向你了。","主动一步，会有意想不到的回响","勇气"),
("你担心的那件事，大概率不会发生。","把注意力放回当下","内心"),
("慢一点，你并没有落后。","按自己的节奏走，也算前进","成长"),
("会有一个好消息，在你快放弃的时候到来。","再坚持一下","希望"),
("你一直回避的那个问题，其实已经有了答案。","承认它，比解决它更需要勇气","内心"),
("把门打开，光会自己进来。","别把自己关在旧故事里","释放"),
("这次，选让你眼睛发亮的那一个。","热爱比正确更重要","选择"),
("答案是肯定的，只是需要你亲手去确认。","别只停在想象里","行动"),
("放下吧，你握得太紧的东西早就不属于你了。","松手之后才有新的位置","释放"),
("允许自己重新开始，任何一天都不算晚。","此刻就是最好的起点","勇气"),
("别用别人的尺子量自己。","你走的是一条只属于你的路","成长"),
("那个你以为过不去的坎，回头看只是个小台阶。","先迈过去，再回头看","勇气"),
("你需要的不是更多时间，而是一个决定。","今天就定下来吧","行动"),
("缘分正在路上，它比你想象的更准时。","保持你本来的样子","缘分"),
("不必让所有人都理解你。","懂你的人会自己靠近","内心"),
("把喜欢的事做久一点，时间会给你答案。","继续做，别急着证明","事业"),
("先照顾好自己，再去照顾世界。","你也很重要","疗愈"),
("你比自己以为的更有力量。","试着把腰挺直一点","勇气"),
("那个迟迟没有回复的消息，其实已经是回复。","别再反复刷新了","感情"),
("答案不在远方，在你今天做的那件小事里。","把眼前的事做好","行动"),
("别害怕失去，真正属于你的不会走散。","能走散的，本来就不够坚定","缘分"),
("去睡一觉，明天再想。","有些答案，需要一颗清醒的脑袋","疗愈"),
("你值得被坚定地选择。","别退而求其次","感情"),
("把“如果当初”换成“接下来”。","过去已经替你交了学费","释放"),
("你正在走的这条路，会有花开。","耐心一点","希望"),
("勇敢一点，被拒绝也没什么大不了。","至少你不必再猜了","勇气"),
("真正适合你的，不会让你一直小心翼翼。","安心才是对的信号","感情"),
("有些告别，是为了给更好的重逢腾位置。","别怕空出来的地方","缘分"),
("今天适合走出去，见见风，也见见人。","门外的世界正在等你","行动"),
("别急着给这件事下结论。","再看一看，还有转机","希望"),
("你已经做得很好了，不用每一步都完美。","完成比完美更重要","疗愈"),
("答案藏在你反复想起的那句话里。","认真对待你的直觉","内心"),
("你越是真诚，越会遇到同频的人。","坦率一点","感情"),
("把今天过好，明天自然会来。","未来是由此刻堆起来的","行动"),
("那个机会还在等你，只是要你先举手。","别怕自己是第一个","事业"),
("你不需要向任何人证明你的价值。","你本来就值得","成长"),
("别把温柔都给了别人。","留一点给自己","疗愈"),
("一段关系让你反复内耗，就是答案。","靠近让你舒展的人","感情"),
("你可以慢慢长大，也可以偶尔退回小孩。","不必时刻坚强","疗愈"),
("别怕走得慢，就怕停在原地。","动起来，一切都会松动","行动"),
("他要是在意你，就不会让你猜。","别替不在乎找借口","感情"),
("相信自己一次，就这一次。","你会比想象中做得更好","勇气"),
("你的努力没有白费，只是还没到开花的时候。","再浇一点水","事业"),
("不要因为害怕失去，就连拥有的机会也放弃。","先试着接住","勇气"),
("答案其实很简单：做那个让你睡得着觉的选择。","安心最重要","选择"),
("有些人只是路过，不必请进房间。","把门留给值得的人","缘分"),
("你今天嘴边挂着的那句“算了”，也许该改成“试试”。","再试一次","行动"),
("雨会停，路会干，你会走过去。","只是时间问题","希望"),
("别急着变好，先试着诚实。","对自己诚实，就是改变的开始","成长"),
("你的善良要带一点锋芒。","温柔，但要有边界","成长"),
("那份迟到的回应，会告诉你等待是值得的。","别否定你曾经的认真","希望"),
("放下比较，你会轻松很多。","别人的进度与你无关","内心"),
("你真正需要的，不是更多选择，而是更少犹豫。","选定了就别回头","选择"),
("这一次，先听自己的。","别人的建议只是参考","内心"),
("会有人在你不经意的时候，为你撑一把伞。","别对世界失去期待","感情"),
("别把所有事情都扛在自己肩上。","说出来，会有人接住你","疗愈"),
("你害怕的那条路，其实走过的人都庆幸自己走了。","恐惧往往只是纸老虎","勇气"),
("别在深夜做决定，也别在委屈时否定自己。","天亮之后会不一样","疗愈"),
("把答案交给行动，而不是交给想象。","做一点，比想一万次有用","行动"),
("你会遇到一个让你不用伪装的人。","在那之前，先好好爱自己","感情"),
("这扇门关上了，是怕你走回旧的房间。","新的门正在别处亮着灯","释放"),
("你的耐心会换来一个惊喜。","再等一小会儿","希望"),
("别把一段糟糕的日子，过成糟糕的一生。","情绪会过去，你也会好起来","疗愈"),
("有些事不必问值不值得。","你当时愿意，就值得","释怀"),
("去表达吧，沉默不会替你留下任何人。","真诚地说出来","感情"),
("别站在原地等一个不会来的人。","转身也是一种前进","释放"),
("你其实早就知道该怎么做了。","只是需要有人对你说：去吧","内心"),
("今天的一个小改变，会带来明年的大不同。","从最小的一步开始","成长"),
("别低估被你忽略的那份热爱。","它会带你走很远","事业"),
("答案会来，但不会在你焦虑的时候来。","先把手里的事做完","希望"),
("你值得拥有一个不需要猜的未来。","明亮、坦荡、向前","希望"),
("有个人正在偷偷为你准备惊喜。","保持期待","缘分"),
("别急着否定一件新事物。","给好奇心一次机会","成长"),
("如果现在很累，就先停下来。","休息也是前进的一部分","疗愈"),
("把目光从别人身上收回来。","你的剧本只由你主演","内心"),
("那个你以为来日方长的人，现在就联系吧。","别让等待变成遗憾","缘分"),
("你终会站在自己曾经仰望的地方。","一步一步来","事业"),
("别急着让所有人满意，先让自己安心。","你的感受同样值得被认真对待","内心"),
("你迈出的那一步，比你想的更有分量。","别小看自己的行动力","行动"),
("有些话现在不说，以后会变成遗憾。","今天就把那句感谢说出口","感情"),
("你不是不够好，只是还没遇到对的人。","别因为一次落空否定自己","感情"),
("把心放宽一点，很多事没有那么糟。","给事情一个变好的可能","疗愈"),
("那个你拖延很久的事，其实只差一个开头。","先做五分钟再说","行动"),
("你比自己想象的更抗压。","走过去，就是新的你","勇气"),
("别在别人的剧本里跑龙套。","去写你自己的那一章","成长"),
("答案有时就藏在一句诚实的“我不知道”里。","允许不确定，才有新可能","内心"),
("机会不会敲门，它只会在你走近时出现。","今天多走一步","事业"),
("好好的告别，也是爱的一部分。","感谢曾经的陪伴","释放"),
("你的情绪不是麻烦，它在提醒你。","听见它，才能安顿它","疗愈"),
("别怕重新选择，路是走出来的。","方向可以调整，脚步不用停","选择"),
("会有一个人，认真听完你想说的话。","你的声音值得被听见","缘分"),
("今天也要为自己做一件开心的小事。","快乐不需要理由","疗愈"),
("别用忙碌逃避那个真正该面对的问题。","停下来，看清楚","内心"),
("你许过的愿，正在悄悄靠近。","继续相信，也继续努力","希望"),
("把批评当成镜子，而不是判决书。","能改的改，能放的放","成长"),
("勇敢不是不害怕，而是害怕也愿意试试。","带着心慌也往前走","勇气"),
("有些付出值得，是因为你问心无愧。","不必等回报来证明","释怀"),
("门关得再紧，也记得给自己留一扇窗。","别把希望也锁起来","希望"),
]
LUCKY_COLORS = [("星夜蓝","#5B8CFF"),("鎏金","#FFD27A"),("月白","#F4F1FF"),("玫瑰粉","#FF7EB6"),("极光青","#63F5FF"),("紫罗兰","#B388FF"),("珊瑚橙","#FF9A6B"),("薄荷绿","#7DFFD1")]

def font(path, size):
    return ImageFont.truetype(path, size)

def gradient_bg(w, h, top, bottom):
    img = Image.new("RGB", (w, h))
    d = ImageDraw.Draw(img)
    for y in range(h):
        t = y / max(1, h - 1)
        c = tuple(int(top[i] * (1 - t) + bottom[i] * t) for i in range(3))
        d.line((0, y, w, y), fill=c)
    return img

def add_glow_layer(base, draw_fn, blur=18, alpha=0.55, color=(255, 210, 120)):
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    draw_fn(d)
    glow = layer.filter(ImageFilter.GaussianBlur(blur))
    glow_a = glow.split()[3].point(lambda a: int(a * alpha))
    glow.putalpha(glow_a)
    base.alpha_composite(glow)
    base.alpha_composite(layer)

def rounded_rect(d, box, radius, outline, width=2):
    d.rounded_rectangle(box, radius=radius, outline=outline, width=width)

def corner_ornament(d, cx, cy, color, r=22):
    d.ellipse((cx-r, cy-r, cx+r, cy+r), outline=color, width=3)
    d.line((cx-r-18, cy, cx+r+18, cy), fill=color, width=2)
    d.line((cx, cy-r-18, cx, cy+r+18), fill=color, width=2)
    d.ellipse((cx-6, cy-6, cx+6, cy+6), fill=color)

def wrap_text(draw, text, fnt, max_w):
    lines = []
    cur = ""
    for ch in text:
        if ch == "\n":
            lines.append(cur); cur = ""; continue
        test = cur + ch
        if draw.textlength(test, font=fnt) <= max_w or not cur:
            cur = test
        else:
            lines.append(cur); cur = ch
    if cur: lines.append(cur)
    return lines

def draw_centered_lines(draw, lines, fnt, cx, y0, line_h, fill):
    y = y0
    for line in lines:
        w = draw.textlength(line, font=fnt)
        draw.text((cx - w/2, y), line, font=fnt, fill=fill)
        y += line_h
    return y

def make_page_bg(w, h, seed):
    top=(11,8,32); bottom=(27,18,58)
    base = gradient_bg(w, h, top, bottom).convert("RGBA")
    rnd = random.Random(seed)
    # nebula glows
    glow = Image.new("RGBA", (w, h), (0,0,0,0))
    gd = ImageDraw.Draw(glow)
    for _ in range(7):
        cx = rnd.randint(0, w); cy = rnd.randint(0, h); r = rnd.randint(w//4, w//2)
        col = rnd.choice([(100,70,220),(40,160,190),(230,120,170),(120,90,255)])
        gd.ellipse((cx-r, cy-r, cx+r, cy+r), fill=col+(rnd.randint(14,32),))
    glow = glow.filter(ImageFilter.GaussianBlur(70))
    base.alpha_composite(glow)
    # stars
    star = Image.new("RGBA", (w, h), (0,0,0,0))
    sd = ImageDraw.Draw(star)
    for _ in range(110):
        x=rnd.randint(24,w-24); y=rnd.randint(24,h-24); s=rnd.choice([1,1,1,2,2,3])
        a=rnd.randint(60,190)
        sd.ellipse((x-s,y-s,x+s,y+s), fill=(255,235,200,a))
    base.alpha_composite(star)
    d = ImageDraw.Draw(base)
    # gold frame
    m=34
    rounded_rect(d, (m, m, w-m, h-m), 26, (255, 209, 122, 235), 4)
    rounded_rect(d, (m+12, m+12, w-m-12, h-m-12), 18, (255, 226, 170, 150), 2)
    rounded_rect(d, (m+22, m+22, w-m-22, h-m-22), 12, (140, 110, 220, 90), 1)
    corner_ornament(d, m+34, m+34, (255, 214, 140, 235), 14)
    corner_ornament(d, w-m-34, m+34, (255, 214, 140, 235), 14)
    corner_ornament(d, m+34, h-m-34, (255, 214, 140, 235), 14)
    corner_ornament(d, w-m-34, h-m-34, (255, 214, 140, 235), 14)
    return base

def save_jpg(img, path, q=90):
    img.convert("RGB").save(path, "JPEG", quality=q, optimize=True)

def make_answer_page(idx, text, sub, cat):
    w,h=720,960
    base = make_page_bg(w, h, 1000+idx*17)
    overlay = Image.new("RGBA", (w,h), (0,0,0,0))
    d = ImageDraw.Draw(overlay)

    # category badge top
    f_cat = font(FONT_HEAD, 28)
    cw = d.textlength(cat, font=f_cat)
    bx = w/2; by = 142
    d.rounded_rectangle((bx-cw/2-28, by-24, bx+cw/2+28, by+24), radius=24, fill=(20,14,48,170), outline=(255,214,140,200), width=2)
    d.text((bx-cw/2, by-16), cat, font=f_cat, fill=(255,226,170,240))
    d.line((w*0.22, 112, bx-cw/2-44, 112), fill=(255,214,140,120), width=2)
    d.line((bx+cw/2+44, 112, w*0.78, 112), fill=(255,214,140,120), width=2)

    # answer text, auto-size
    for fs in (62, 58, 54, 50, 46, 42):
        f_ans = font(FONT_HEAD, fs)
        lines = wrap_text(d, text, f_ans, 530)
        lh = int(fs*1.42)
        if len(lines)*lh <= 340:
            break
    total_h = len(lines)*lh
    y0 = 420 - total_h/2
    # glow behind text
    glow = Image.new("RGBA", (w,h), (0,0,0,0))
    gd = ImageDraw.Draw(glow)
    draw_centered_lines(gd, lines, f_ans, w/2, y0, lh, (255, 205, 120, 150))
    glow = glow.filter(ImageFilter.GaussianBlur(10))
    base.alpha_composite(glow)
    draw_centered_lines(d, lines, f_ans, w/2, y0, lh, (250, 246, 255, 255))

    # decorative divider
    dy = 640
    d.line((w/2-150, dy, w/2-24, dy), fill=(255,214,140,200), width=2)
    d.line((w/2+24, dy, w/2+150, dy), fill=(255,214,140,200), width=2)
    d.ellipse((w/2-9, dy-9, w/2+9, dy+9), outline=(255,214,140,240), width=2)
    d.ellipse((w/2-3, dy-3, w/2+3, dy+3), fill=(255,226,170,255))

    # hint
    f_sub = font(FONT_BODY, 32)
    sub_lines = wrap_text(d, "「" + sub + "」", f_sub, 520)
    sy = dy + 38
    for line in sub_lines:
        lw = d.textlength(line, font=f_sub)
        d.text((w/2-lw/2, sy), line, font=f_sub, fill=(255, 226, 170, 235))
        sy += 46

    # lucky info
    color_name, color_hex = LUCKY_COLORS[idx % len(LUCKY_COLORS)]
    lucky_num = 1 + (idx*7 + 3) % 9
    f_small = font(FONT_BODY, 24)
    fy = 820
    rgb = tuple(int(color_hex[i:i+2], 16) for i in (1,3,5))
    txt1 = "幸运色 · " + color_name
    txt2 = "幸运数字 · " + str(lucky_num)
    t1w = d.textlength(txt1, font=f_small); t2w = d.textlength(txt2, font=f_small)
    total = t1w + 46 + t2w
    sx = w/2 - total/2
    d.ellipse((sx, fy+4, sx+20, fy+24), fill=rgb+(255,), outline=(255,255,255,180), width=1)
    d.text((sx+30, fy), txt1, font=f_small, fill=(230,220,255,230))
    d.text((sx+t1w+46, fy), txt2, font=f_small, fill=(230,220,255,230))

    # page number
    f_num = font(FONT_BODY, 20)
    numtxt = f"—  {idx+1:02d} / {len(ANSWERS)}  —"
    nw = d.textlength(numtxt, font=f_num)
    d.text((w/2-nw/2, 878), numtxt, font=f_num, fill=(190,175,235,170))

    base.alpha_composite(overlay)
    save_jpg(base, os.path.join(OUT, "pages", f"page_{idx:02d}.jpg"), 90)
    return {"id": idx, "text": text, "sub": sub, "category": cat, "luckyColorName": color_name, "luckyColorHex": color_hex, "luckyNumber": lucky_num}

print("generating answer pages...")
records = [make_answer_page(i, *a) for i, a in enumerate(ANSWERS)]
with open(os.path.join(OUT, "answers.json"), "w", encoding="utf-8") as f:
    json.dump(records, f, ensure_ascii=False, indent=2)

# Left page
w,h=720,960
base = make_page_bg(w, h, 77)
ov = Image.new("RGBA", (w,h), (0,0,0,0)); d = ImageDraw.Draw(ov)
f_title = font(FONT_HEAD, 56)
t1 = "在心里默念"
t2 = "你的问题"
for i,t in enumerate((t1,t2)):
    tw = d.textlength(t, font=f_title); d.text((w/2-tw/2, 185+i*76), t, font=f_title, fill=(252,246,255,255))
f_sub = font(FONT_BODY, 28)
sub = "把此刻最想知道的事，交给这本书"
sw = d.textlength(sub, font=f_sub); d.text((w/2-sw/2, 358), sub, font=f_sub, fill=(210,198,255,235))
# arcane circle
cx,cy=w/2,565
for r,wd,col in ((150,3,(255,214,140,230)),(132,2,(126,249,255,190)),(112,1,(180,150,255,150))):
    d.ellipse((cx-r,cy-r,cx+r,cy+r), outline=col, width=wd)
for k in range(8):
    ang=math.pi*2*k/8
    x1=cx+math.cos(ang)*112; y1=cy+math.sin(ang)*112; x2=cx+math.cos(ang)*150; y2=cy+math.sin(ang)*150
    d.line((x1,y1,x2,y2), fill=(255,214,140,200), width=2)
# star polygon
pts=[]
for k in range(10):
    ang=-math.pi/2 + math.pi*2*k/10
    r=120 if k%2==0 else 48
    pts.append((cx+math.cos(ang)*r, cy+math.sin(ang)*r))
d.polygon(pts, outline=(255,226,170,210))
f_q = font(FONT_HEAD, 40)
d.text((cx-d.textlength("？", font=f_q)/2, cy-28), "？", font=f_q, fill=(255,226,170,230))
f_hint = font(FONT_BODY, 30)
for i,t in enumerate(("轻点任意处 或 单次捏合", "翻开属于你的答案")):
    tw=d.textlength(t, font=f_hint); d.text((w/2-tw/2, 760+i*46), t, font=f_hint, fill=(255,226,170,235))
f_foot = font(FONT_BODY, 20)
foot="THE BOOK OF ANSWERS"
fw=d.textlength(foot, font=f_foot); d.text((w/2-fw/2, 872), foot, font=f_foot, fill=(175,160,230,170))
base.alpha_composite(ov); save_jpg(base, os.path.join(OUT, "page_left.jpg"), 90)

# Cover
size=1024
base = gradient_bg(size, size, (32, 15, 66), (78, 32, 116)).convert("RGBA")
rnd=random.Random(5)
glow=Image.new("RGBA",(size,size),(0,0,0,0)); gd=ImageDraw.Draw(glow)
for _ in range(8):
    cx=rnd.randint(0,size); cy=rnd.randint(0,size); r=rnd.randint(220,520)
    gd.ellipse((cx-r,cy-r,cx+r,cy+r), fill=rnd.choice([(140,60,220),(60,120,220),(230,90,150)])+(22,))
glow=glow.filter(ImageFilter.GaussianBlur(90)); base.alpha_composite(glow)
d=ImageDraw.Draw(base)
# leather texture lines
for _ in range(220):
    x=rnd.randint(0,size); y=rnd.randint(0,size); l=rnd.randint(4,18)
    d.line((x,y,x+l,y+rnd.randint(-3,3)), fill=(255,255,255,rnd.randint(3,9)))
# borders
for m,wd,col in ((42,6,(255,209,122,245)),(62,2,(255,232,190,180)),(88,1,(130,105,220,130))):
    rounded_rect(d,(m,m,size-m,size-m),34 if m<80 else 22,col,wd)
corner_ornament(d, 92, 92, (255,220,150,240), 18)
corner_ornament(d, size-92, 92, (255,220,150,240), 18)
corner_ornament(d, 92, size-92, (255,220,150,240), 18)
corner_ornament(d, size-92, size-92, (255,220,150,240), 18)
# central sigil
cx,cy=size/2, 455
vis=Image.new("RGBA",(size,size),(0,0,0,0)); vd=ImageDraw.Draw(vis)
for r,wd,col in ((210,5,(255,214,140,235)),(182,3,(126,249,255,210)),(156,2,(180,150,255,170))):
    vd.ellipse((cx-r,cy-r,cx+r,cy+r), outline=col, width=wd)
for k in range(12):
    ang=math.pi*2*k/12
    x1=cx+math.cos(ang)*156; y1=cy+math.sin(ang)*156; x2=cx+math.cos(ang)*210; y2=cy+math.sin(ang)*210
    vd.line((x1,y1,x2,y2), fill=(255,224,160,220), width=3)
pts=[]
for k in range(10):
    ang=-math.pi/2 + math.pi*2*k/10
    r=168 if k%2==0 else 66
    pts.append((cx+math.cos(ang)*r, cy+math.sin(ang)*r))
vd.polygon(pts, outline=(255,232,190,230), fill=(30, 18, 70, 70))
for k in range(4):
    ang=math.pi*2*k/4 + math.pi/4
    x1=cx+math.cos(ang)*120; y1=cy+math.sin(ang)*120; x2=cx+math.cos(ang+math.pi)*120; y2=cy+math.sin(ang+math.pi)*120
    vd.line((x1,y1,x2,y2), fill=(255,214,140,150), width=2)
vd.ellipse((cx-16,cy-16,cx+16,cy+16), fill=(255,232,190,245))
blur=vis.filter(ImageFilter.GaussianBlur(16)); base.alpha_composite(blur); base.alpha_composite(vis)
# title
f_big=font(FONT_HEAD, 118)
title="答案之书"
tw=d.textlength(title, font=f_big)
# glow title
tg=Image.new("RGBA",(size,size),(0,0,0,0)); td=ImageDraw.Draw(tg)
td.text((cx-tw/2, 690), title, font=f_big, fill=(255,200,110,180))
tg=tg.filter(ImageFilter.GaussianBlur(14)); base.alpha_composite(tg)
d.text((cx-tw/2, 690), title, font=f_big, fill=(255, 240, 210, 255))
f_en=font(FONT_BODY, 34)
en="THE BOOK OF ANSWERS"
ew=d.textlength(en, font=f_en); d.text((cx-ew/2, 838), en, font=f_en, fill=(255,222,160,240))
d.line((cx-170, 896, cx-20, 896), fill=(255,214,140,190), width=2)
d.line((cx+20, 896, cx+170, 896), fill=(255,214,140,190), width=2)
d.ellipse((cx-7,889,cx+7,903), outline=(255,214,140,230), width=2)
f_small=font(FONT_BODY, 22)
foot="NEON ARCANA  ·  ASK  ·  REVEAL  ·  BELIEVE"
fw=d.textlength(foot, font=f_small); d.text((cx-fw/2, 928), foot, font=f_small, fill=(205,190,250,210))
save_jpg(base, os.path.join(OUT, "cover.jpg"), 92)

# magic circle overlay RGBA (for floor / backdrop)
size=1024
img=Image.new("RGBA",(size,size),(0,0,0,0)); d=ImageDraw.Draw(img)
cx=cy=size/2
for r,wd,col in ((470,3,(255,214,140,110)),(430,2,(126,249,255,90)),(350,3,(255,214,140,140)),(300,2,(160,130,255,110)),(180,2,(126,249,255,110))):
    d.ellipse((cx-r,cy-r,cx+r,cy+r), outline=col, width=wd)
for k in range(24):
    ang=math.pi*2*k/24
    r1,r2=(430,470) if k%3 else (420,470)
    d.line((cx+math.cos(ang)*r1, cy+math.sin(ang)*r1, cx+math.cos(ang)*r2, cy+math.sin(ang)*r2), fill=(255,225,170,140), width=3 if k%3==0 else 2)
for k in range(6):
    pts=[]
    ang0=math.pi*2*k/6
    for j in range(3):
        ang=ang0+math.pi*2*j/3
        pts.append((cx+math.cos(ang)*350, cy+math.sin(ang)*350))
    d.polygon(pts, outline=(255,214,140,90))
for k in range(100):
    ang=rnd.random()*math.pi*2; r=rnd.randint(60,460)
    x=cx+math.cos(ang)*r; y=cy+math.sin(ang)*r; s=rnd.choice([1,2,3])
    d.ellipse((x-s,y-s,x+s,y+s), fill=(200,240,255,rnd.randint(60,180)))
img=img.filter(ImageFilter.GaussianBlur(1.2))
# glow copy
g=img.filter(ImageFilter.GaussianBlur(12)); out=Image.new("RGBA",(size,size),(0,0,0,0)); out.alpha_composite(g); out.alpha_composite(img)
out.save(os.path.join(OUT,"magic_circle.png"))

# spark sprite
s=128
sp=Image.new("RGBA",(s,s),(0,0,0,0)); px=[]; c=(s-1)/2.0
for y in range(s):
    for x in range(s):
        dist=math.sqrt((x-c)**2+(y-c)**2)
        core=max(0.0, 1.0-dist/(s*0.46))**2.2
        spike=math.exp(-(abs(x-c)/(s*0.055)))*max(0.0, 1.0-abs(y-c)/(s*0.42)) + math.exp(-(abs(y-c)/(s*0.055)))*max(0.0, 1.0-abs(x-c)/(s*0.42))
        a=max(0.0, min(1.0, core*0.9 + spike*0.55))
        px.append((255, int(220+35*a), int(150+80*a), int(a*255)))
sp.putdata(px); sp.save(os.path.join(OUT,"spark.png"))

# hint textures
def make_hint(text, path):
    w,h=1024,256
    img=Image.new("RGBA",(w,h),(0,0,0,0)); d=ImageDraw.Draw(img)
    f=font(FONT_BODY, 54)
    tw=d.textlength(text, font=f)
    # pill background
    d.rounded_rectangle((w/2-tw/2-54, h/2-58, w/2+tw/2+54, h/2+58), radius=58, fill=(18,12,46,130), outline=(255,214,140,200), width=3)
    g=Image.new("RGBA",(w,h),(0,0,0,0)); gd=ImageDraw.Draw(g)
    gd.text((w/2-tw/2, h/2-34), text, font=f, fill=(255,205,120,190))
    g=g.filter(ImageFilter.GaussianBlur(8)); img.alpha_composite(g)
    d.text((w/2-tw/2, h/2-34), text, font=f, fill=(255,238,205,255))
    img.save(path)
make_hint("轻点 或 捏合  ·  翻开答案之书", os.path.join(OUT,"hint_idle.png"))
make_hint("轻点 或 捏合  ·  再问一次", os.path.join(OUT,"hint_open.png"))

# App icon 512
ic=Image.new("RGBA",(512,512),(0,0,0,0)); d=ImageDraw.Draw(ic)
d.rounded_rectangle((16,16,496,496), radius=112, fill=(22,12,52,255), outline=(255,214,140,255), width=10)
d.rounded_rectangle((40,40,472,472), radius=90, outline=(130,105,220,200), width=3)
cx=cy=256
for r,wd,col in ((150,5,(255,214,140,240)),(122,3,(126,249,255,200))):
    d.ellipse((cx-r,cy-r,cx+r,cy+r), outline=col, width=wd)
pts=[]
for k in range(10):
    ang=-math.pi/2+math.pi*2*k/10; r=135 if k%2==0 else 52
    pts.append((cx+math.cos(ang)*r, cy+math.sin(ang)*r))
d.polygon(pts, outline=(255,232,190,230))
f=font(FONT_HEAD, 150)
d.text((cx-d.textlength("答",font=f)/2, cy-84), "答", font=f, fill=(255,242,214,255))
ic.save(os.path.join(ART,"icon.png"))
print("done pages=", len(records))

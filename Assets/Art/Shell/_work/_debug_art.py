# -*- coding: utf-8 -*-
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import make_art as M
from PIL import Image, ImageDraw
print('module ok', flush=True)
img = Image.new('RGBA', (800, 800), (12, 11, 10, 255))
d = ImageDraw.Draw(img)
print('img ok', flush=True)
M.dashed_circle(d, 400, 400, 300, (51, 45, 39), dash=20, gap=16, width=2)
print('dashed ok', flush=True)
fnt = M.f(M.MONO, 22)
M.radial_text(img, 'CH.01', 400, 400, 200, 0, fnt, (200, 200, 200, 255))
print('radial ok', flush=True)
M.bar(img, 400, 400, 0, 60, 6, fill=(69, 196, 214, 255))
print('bar ok', flush=True)
M.hall_topdown()
print('topdown ok', flush=True)

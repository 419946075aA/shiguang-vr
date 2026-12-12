# -*- coding: utf-8 -*-
"""Build design/overview_u1u3.png: contact sheet of the U1/U2/U3 UI mocks.

Usage:  python design/contact_sheet.py
Requires: Pillow.
"""
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
SHOTS = os.path.join(HERE, 'shots')
OUT = os.path.join(HERE, 'overview_u1u3.png')
FONT_PATH = os.path.join(ROOT, 'assets', 'fonts', 'NotoSansSC-Regular.ttf')

ITEMS = [
    ('u01', 'U01 筑图 2024 · 总平面（缺失态）  D03'),
    ('u02', 'U02 筑图 2024 · 版本历史  D04'),
    ('u03', 'U03 筑图 2024 · 版本比较  D05'),
    ('u04', 'U04 筑图 2024 · 冲突检查  D06'),
    ('u05', 'U05 筑图 2024 · 图签编辑器  D07'),
    ('u06', 'U06 筑图 2024 · 字体替换'),
    ('u07', 'U07 筑图 2024 · 新院子'),
    ('u08', 'U08 共享盘 · 文件列表  D08'),
    ('u09', 'U09 共享盘 · 最近活动  D09'),
    ('u10', 'U10 共享盘 · 04_参考/1998  D08'),
    ('u11', 'U11 共享盘 · 03_调研/居民访谈  D08'),
    ('u12', 'U12 PDF 阅读器 · 封面  D04-01'),
    ('u13', 'U13 PDF 阅读器 · 内页 1  D04-01'),
    ('u14', 'U14 PDF 阅读器 · 内页 2 总平面  D04-01'),
    ('u15', 'U15 PDF 阅读器 · 内页 3 评审意见  D04-01'),
    ('u16', 'U16 投标平台 · 自检（未通过）  D10'),
    ('u17', 'U17 投标平台 · 自检（通过）  D11'),
    ('u18', 'U18 投标平台 · 报名表  D12'),
    ('u19', 'U19 投标平台 · 提交确认  D13'),
    ('u20', 'U20 提交确认 · 拦截：顾问为空  D13'),
    ('u21', 'U21 提交确认 · 拦截：署名不一致  D13'),
    ('u22', 'U22 提交确认 · 拦截：玻璃盒 + 周启明  D13'),
    ('u23', 'U23 投标平台 · 提交成功回执  D14'),
    ('u24', 'U24 投标平台 · 撤回投标  D15'),
    ('u25', 'U25 投标平台 · 撤回成功（验证码）  D15'),
]

COLS = 4
CELL_W, CELL_H = 500, 330
THUMB_W, THUMB_H = 470, 264
MARGIN = 36
HEAD = 110

BG = (20, 23, 28)
PLATE = (28, 32, 39)
EDGE = (58, 65, 76)
INK = (232, 230, 225)
SOFT = (154, 161, 173)
ACCENT = (91, 124, 153)


def fit(img, box_w, box_h):
    w, h = img.size
    scale = min(box_w / w, box_h / h)
    return img.resize((max(1, int(w * scale)), max(1, int(h * scale))), Image.LANCZOS)


def main():
    rows = (len(ITEMS) + COLS - 1) // COLS
    width = MARGIN * 2 + COLS * CELL_W
    height = HEAD + MARGIN + rows * CELL_H + MARGIN
    sheet = Image.new('RGB', (width, height), BG)
    draw = ImageDraw.Draw(sheet)

    title_font = ImageFont.truetype(FONT_PATH, 40)
    label_font = ImageFont.truetype(FONT_PATH, 21)
    note_font = ImageFont.truetype(FONT_PATH, 18)

    draw.text((MARGIN, 26), '《拾光集》CH.04《第七版》 界面视觉稿 · U1/U2/U3', font=title_font, fill=INK)
    draw.text((MARGIN, 76), '文字逐字取自 02-文案.md · 色板与字号见 03-美术与界面规范.md §2 / §3',
              font=note_font, fill=SOFT)
    draw.line([(MARGIN, HEAD - 14), (width - MARGIN, HEAD - 14)], fill=EDGE, width=2)

    for i, (name, label) in enumerate(ITEMS):
        r, c = divmod(i, COLS)
        x = MARGIN + c * CELL_W
        y = HEAD + MARGIN + r * CELL_H
        path = os.path.join(SHOTS, name + '.png')
        draw.rectangle([x, y, x + CELL_W - 16, y + CELL_H - 16], fill=PLATE, outline=EDGE, width=1)
        if os.path.exists(path):
            im = Image.open(path).convert('RGB')
            im = fit(im, THUMB_W, THUMB_H)
            ix = x + (CELL_W - 16 - im.width) // 2
            iy = y + 12 + (THUMB_H - im.height) // 2
            sheet.paste(im, (ix, iy))
        else:
            draw.text((x + 20, y + 110), 'missing', font=note_font, fill=SOFT)
        draw.rectangle([x + 4, y + CELL_H - 44, x + 10, y + CELL_H - 22], fill=ACCENT)
        draw.text((x + 20, y + CELL_H - 47), label, font=label_font, fill=INK)

    sheet.save(OUT)
    print('wrote', OUT, sheet.size)


if __name__ == '__main__':
    main()

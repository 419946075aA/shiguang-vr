# -*- coding: utf-8 -*-
"""Build design/overview_u456.png: a contact sheet of the U4/U5/U6 UI mocks in design/shots.

Usage:  python design/contact_sheet_u456.py
Requires: Pillow.
"""
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
SHOTS = os.path.join(HERE, 'shots')
OUT = os.path.join(HERE, 'overview_u456.png')
FONT_PATH = os.path.join(ROOT, 'assets', 'fonts', 'NotoSansSC-Regular.ttf')

ITEMS = [
    ('u4a', 'U4-1 绘图仪队列 · 任务列表 + 卡纸态'),
    ('u4b', 'U4-2 绘图仪队列 · A3 校样预览'),
    ('u5a', 'U5-1 衡远协作 · 会话列表'),
    ('u5b', 'U5-2 衡远协作 · 周启明会话（草图）'),
    ('u5c', 'U5-3 周启明回复 · 选 1'),
    ('u5d', 'U5-4 周启明回复 · 选 2'),
    ('u5e', 'U5-5 周启明回复 · 选 3'),
    ('u5f', 'U5-6 周启明 · 18 秒语音'),
    ('u5g', 'U5-7 衡远协作 · 罗敏会话'),
    ('u5h', 'U5-8 罗敏回复 · 选 1'),
    ('u5i', 'U5-9 罗敏回复 · 选 2'),
    ('u5j', 'U5-10 罗敏回复 · 选 3'),
    ('u5k', 'U5-11 语音通话 · 周启明'),
    ('u5l', 'U5-12 语音通话 · 罗敏'),
    ('u5m', 'U5-13 短信 · 回执与验证码'),
    ('u5n', 'U5-14 日历 · 11 月 29 日'),
    ('u6a', 'U6-1 邮件客户端 · 收件箱列表'),
    ('u6b', 'U6-2 邮件客户端 · 罗敏邮件'),
    ('u6c', 'U6-3 周启明 2019 旧邮件 + 未发草稿'),
    ('u6d', 'U6-4 顾问确认函模板邮件'),
    ('u6e', 'U6-5 组委会通知 · 入围（E04-A）'),
    ('u6f', 'U6-6 组委会通知 · 中标（E04-B）'),
    ('u6g', 'U6-7 组委会通知 · 入围未中（E04-C）'),
    ('u6h', 'U6-8 邮件客户端 · 草稿箱'),
]

COLS = 4
CELL_W, CELL_H = 560, 440
THUMB_W, THUMB_H = 524, 356
MARGIN = 40
HEAD = 120

BG = (20, 23, 28)
PLATE = (28, 32, 39)
EDGE = (58, 63, 72)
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
    label_font = ImageFont.truetype(FONT_PATH, 23)
    note_font = ImageFont.truetype(FONT_PATH, 19)

    draw.text((MARGIN, 28), '《拾光集》CH.04《第七版》 界面视觉稿 · U4 / U5 / U6', font=title_font, fill=INK)
    draw.text((MARGIN, 78), '文字逐字取自 02-文案.md · 画布尺寸与色板见 03-美术与界面规范.md · U1–U3 见另一组 base.css',
              font=note_font, fill=SOFT)
    draw.line([(MARGIN, HEAD - 14), (width - MARGIN, HEAD - 14)], fill=EDGE, width=2)

    for i, (name, label) in enumerate(ITEMS):
        r, c = divmod(i, COLS)
        x = MARGIN + c * CELL_W
        y = HEAD + MARGIN + r * CELL_H
        path = os.path.join(SHOTS, name + '.png')
        draw.rectangle([x, y, x + CELL_W - 20, y + CELL_H - 20], fill=PLATE, outline=EDGE, width=1)
        if os.path.exists(path):
            im = Image.open(path).convert('RGB')
            im = fit(im, THUMB_W, THUMB_H)
            ix = x + (CELL_W - 20 - im.width) // 2
            iy = y + 12 + (THUMB_H - im.height) // 2
            draw.rectangle([ix - 1, iy - 1, ix + im.width, iy + im.height], outline=EDGE, width=1)
            sheet.paste(im, (ix, iy))
        else:
            draw.text((x + 24, y + 120), 'missing', font=note_font, fill=SOFT)
        draw.rectangle([x + 6, y + CELL_H - 50, x + 12, y + CELL_H - 26], fill=ACCENT)
        draw.text((x + 22, y + CELL_H - 54), label, font=label_font, fill=INK)

    sheet.save(OUT)
    print('wrote', OUT, sheet.size)


if __name__ == '__main__':
    main()

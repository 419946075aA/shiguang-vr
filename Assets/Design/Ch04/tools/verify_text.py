# -*- coding: utf-8 -*-
"""《拾光集》CH.04 U1/U2/U3 界面视觉稿 · 界面文字逐字比对

用法：python design/tools/verify_text.py
规则：界面上出现的每一段文字，必须逐字取自
  · 02-文案.md（正文文案来源）
  · 03-美术与界面规范.md（规范明文规定的界面结构名）
  · CHROME（软件外壳词汇，仅菜单栏等结构性文字，单独列出）
比对时忽略空白差异（HTML 换行/缩进会造成噪声），但保留所有标点与字词。
"""
import io, os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
DESIGN = os.path.dirname(HERE)
CH = os.path.dirname(DESIGN)
DECK = os.path.join(CH, '02-文案.md')
SPEC = os.path.join(CH, '03-美术与界面规范.md')

# 软件外壳词汇：菜单栏等结构性文字，不属于剧情文案，单独列出
CHROME = [
    '文件', '编辑', '视图', '插入', '格式', '工具', '帮助',
    '当前', '替换为', '属性', '位置', '名称', '修改人', '时间', '修改备注',
    '页面', '缩放', '预览', '属性', '属性',
]

def norm(s):
    s = s.replace('\u3000', ' ')
    s = re.sub(r'\s+', ' ', s).strip()
    return s

def nospace(s):
    return re.sub(r'\s+', '', s)

def load_md(path):
    raw = io.open(path, encoding='utf-8').read()
    raw = raw.replace('**', '').replace('\u0060', '')
    lines = []
    for ln in raw.split('\n'):
        ln = ln.strip()
        if not ln:
            continue
        ln = re.sub(r'^>\s?', '', ln)
        ln = re.sub(r'^#+\s*', '', ln)
        ln = re.sub(r'^[-*]\s+', '', ln)
        if set(ln) <= set('|-: '):      # 表格分隔行
            continue
        if ln.startswith('|'):
            cells = [c.strip() for c in ln.strip('|').split('|')]
            lines.extend([c for c in cells if c])
        else:
            lines.append(ln)
    return '\n'.join(lines)

def html_text(path):
    s = io.open(path, encoding='utf-8').read()
    s = re.sub(r'<title[^>]*>.*?</title>', ' ', s, flags=re.S)
    s = re.sub(r'<style[^>]*>.*?</style>', ' ', s, flags=re.S)
    s = re.sub(r'<script[^>]*>.*?</script>', ' ', s, flags=re.S)
    s = re.sub(r'<!--.*?-->', ' ', s, flags=re.S)
    s = re.sub(r'<[^>]+>', '\n', s)
    parts = [norm(x) for x in s.split('\n')]
    return [p for p in parts if p and not re.fullmatch(r'[\s\u00b7\u2192\u2014\u2500\u2502\u25a1\u25cb\u2611\u2713\u2717\u26a0\u00d7\u00b7/\\|\-\u00b7]+', p)]

def main():
    deck = load_md(DECK)
    spec = load_md(SPEC)
    deck_ns, spec_ns = nospace(deck), nospace(spec)
    files = sorted(f for f in os.listdir(DESIGN) if re.fullmatch(r'u\d\d\.html', f))
    total, ok, spec_ok, chrome, bad = 0, 0, 0, 0, []
    for f in files:
        for t in html_text(os.path.join(DESIGN, f)):
            total += 1
            tn = nospace(t)
            if not tn:
                continue
            if tn in deck_ns:
                ok += 1
            elif tn in spec_ns:
                spec_ok += 1
            elif any(nospace(c) == tn for c in CHROME):
                chrome += 1
            else:
                bad.append((f, t))
    print('文件：%d 个（u01–u25）' % len(files))
    print('文字片段总数：%d' % total)
    print('  ① 逐字命中 02-文案.md        ：%d' % ok)
    print('  ② 命中 03-美术与界面规范.md  ：%d（规范明文规定的界面结构名）' % spec_ok)
    print('  ③ 软件外壳词汇（CHROME 白名单）：%d' % chrome)
    print('  ④ 未命中                     ：%d' % len(bad))
    if bad:
        print()
        print('── 未命中明细 ──')
        for f, t in bad:
            print('  [%s] %s' % (f, t))
    else:
        print()
        print('结论：全部界面文字均为逐字引用，无自创文案。')
    return 0 if not bad else 1

if __name__ == '__main__':
    sys.exit(main())

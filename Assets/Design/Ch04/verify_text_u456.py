# -*- coding: utf-8 -*-
"""逐字核对：design/u*.html 里出现的界面文字是否逐字取自 02-文案.md。

用法：python design/verify_text_u456.py
判定规则
  · 片段 = HTML 中每个「文本节点」（trim 后非空、且不只是标点/符号）。
  · 若该文本在 02-文案.md 中逐字出现（忽略空白与换行）-> 命中。
  · 否则若出现在 03-美术与界面规范.md 中 -> 记为「结构标签」，非剧情文案。
  · 否则 -> 未找到（需修正）。
"""
import os
import re
from html.parser import HTMLParser

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
COPY = os.path.join(ROOT, '02-文案.md')
SPEC = os.path.join(ROOT, '03-美术与界面规范.md')

SKIP_TAGS = {'style', 'script', 'title', 'head'}
VOID_TAGS = {'meta', 'link', 'br', 'hr', 'img', 'input', 'source', 'path', 'rect',
             'circle', 'line', 'polyline', 'polygon', 'ellipse', 'use', 'stop'}

PUNCT_ONLY = re.compile(
    r'^[\s\u3000\u00b7\u2022\u2192\u2500\u2014\u2013\u2502\u2500_\-·、，,。.：:；;！!？?（）()《》「」【】\[\]\"\'‘’“”/\\|]+$')


class Collector(HTMLParser):
    """收集全部可见文本节点。"""

    def __init__(self):
        HTMLParser.__init__(self, convert_charrefs=True)
        self.skip = 0
        self.nodes = []

    def handle_starttag(self, tag, attrs):
        if tag in VOID_TAGS:
            return
        if tag in SKIP_TAGS:
            self.skip += 1

    def handle_startendtag(self, tag, attrs):
        return

    def handle_endtag(self, tag):
        if tag in VOID_TAGS:
            return
        if tag in SKIP_TAGS and self.skip:
            self.skip -= 1

    def handle_data(self, data):
        if self.skip:
            return
        t = data.strip()
        if t:
            self.nodes.append(t)


def norm(s):
    return re.sub(r'[\s\u3000]+', '', s)


def main():
    with open(COPY, encoding='utf-8') as f:
        src = norm(f.read())
    with open(SPEC, encoding='utf-8') as f:
        spec = norm(f.read())

    files = sorted([f for f in os.listdir(HERE) if re.match(r'^u[456][a-z]\.html$', f)])
    total_ok = total_spec = total_bad = 0
    spec_items = {}
    bad_items = []
    for name in files:
        with open(os.path.join(HERE, name), encoding='utf-8') as f:
            html = f.read()
        c = Collector()
        c.feed(html)
        seen = set()
        ok = sp = bad = 0
        for t in c.nodes:
            if PUNCT_ONLY.match(t) or t in seen:
                continue
            seen.add(t)
            n = norm(t)
            if not n:
                continue
            if n in src:
                ok += 1
            elif n in spec:
                sp += 1
                spec_items.setdefault(t, set()).add(name)
            else:
                bad += 1
                bad_items.append((name, t))
        total_ok += ok
        total_spec += sp
        total_bad += bad
        print('%-10s 逐字命中 %3d   仅见于 03 规范 %3d   未找到 %3d' % (name, ok, sp, bad))

    print('')
    print('合计：逐字命中 %d ｜ 仅见于 03 规范 %d ｜ 未找到 %d' % (total_ok, total_spec, total_bad))
    print('')
    print('--- 仅见于 03 规范（结构性标签，非剧情文案） ---')
    for t, names in sorted(spec_items.items()):
        print('  %-44s %s' % (t, ','.join(sorted(names))))
    print('')
    print('--- 完全未找到（需修正） ---')
    if not bad_items:
        print('  （无）')
    for name, t in bad_items:
        print('  %-10s %s' % (name, t))


if __name__ == '__main__':
    main()

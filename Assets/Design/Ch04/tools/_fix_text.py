# -*- coding: utf-8 -*-
import io, os
D = r'D:\拾光集_CH04\chapters\04-第七版\design'
def rw(name, pairs):
    p = os.path.join(D, name)
    s = io.open(p, encoding='utf-8').read()
    for old, new in pairs:
        if old not in s:
            print('   MISS %s :: %s' % (name, old[:60]))
            continue
        s = s.replace(old, new)
    io.open(p, 'w', encoding='utf-8', newline='').write(s)
    print('   ok', name)

IDS = '　'   # 全角空格

# A. CAD 状态条：去掉自造坐标
for f in ['u01.html','u02.html','u03.html','u04.html','u05.html','u06.html','u07.html']:
    rw(f, [('<span class="k">坐标</span><span class="mono">X 1042.35　Y 613.20</span>\n    ', ''),
           ('<span class="k">坐标</span><span class="mono">X 1042.35　Y 613.20</span>', '')])

# B. u03 版本比较
rw('u03.html', [
 ('<span class="sub">v6 → v8</span>', '<span class="sub"><span class="mono">v6</span> <span style="color:var(--accent)">→</span> <span class="mono">v8</span></span>'),
 ('<div class="small dimmer" style="margin-top:8px">A-COURTYARD　A-TREE　A-PAVING</div>',
  '<div class="small dimmer" style="margin-top:8px"><span class="mono">A-COURTYARD</span>　<span class="mono">A-TREE</span>　<span class="mono">A-PAVING</span></div>'),
 ('<div class="small dimmer" style="margin-top:8px">GLASS_ATRIUM　RAMP_WEST</div>',
  '<div class="small dimmer" style="margin-top:8px"><span class="mono">GLASS_ATRIUM</span>　<span class="mono">RAMP_WEST</span></div>'),
 ('<div class="sec">差异明细</div>', '<div class="sec">差异</div>'),
 ('<div class="sec" style="margin-top:26px">对照</div>', '<div class="sec" style="margin-top:26px">版本</div>'),
])

# C. u04 冲突检查副标题
rw('u04.html', [
 ('<span class="sub">RAMP_WEST / A-COURTYARD</span>',
  '<span class="sub"><span class="mono">RAMP_WEST</span> / <span class="mono">A-COURTYARD</span></span>'),
])

# D. u06 嵌入字体
rw('u06.html', [
 ('<span class="btn">☑ 嵌入字体</span>', '<span class="btn"><span>☑</span>嵌入字体</span>'),
])

# E. u08/u09 文件行备注拆行
for f in ['u08.html','u09.html']:
    rw(f, [('<div class="fm">罗敏' + IDS + '按评审偏好，改玻璃盒' + IDS + '署名按新规</div>',
            '<div class="fm"><span>罗敏</span>' + IDS + '<span>按评审偏好，改玻璃盒</span>' + IDS + '<span>署名按新规</span></div>')])

# F. u09 最近活动卡
rw('u09.html', [
 ('<div class="mono small dimmer" style="margin-top:6px">v8_2024-11-28_罗敏_最终' + IDS + '11-28 22:41</div>',
  '<div class="mono small dimmer" style="margin-top:6px"><span>v8_2024-11-28_罗敏_最终</span>' + IDS + '<span>11-28 22:41</span></div>'),
])

# G. u11 状态条路径
rw('u11.html', [
 ('<span class="mono">\\\\HY-SERVER\\项目\\2024\\白沙图书馆\\03_调研\\居民访谈</span>',
  '<span class="mono">\\\\HY-SERVER\\项目\\2024\\白沙图书馆</span>　<span class="mono">03_调研/居民访谈</span>'),
])

# H. u12-u15 PDF 底栏：页码改用文案页名，去掉缩放百分比
pdfbar = {
 'u12.html': '封面',
 'u13.html': '内页 1：手写设计说明',
 'u14.html': '内页 2：总平面图',
 'u15.html': '内页 3：评审意见复印件',
}
for f, label in pdfbar.items():
    rw(f, [('<span class="mono" style="margin-left:8px">%s</span>' % ('1 / 5' if f=='u12.html' else '2 / 5' if f=='u13.html' else '3 / 5' if f=='u14.html' else '4 / 5'),
            '<span style="margin-left:8px">%s</span>' % label),
           ('    <span class="mono">100%</span>\n', ''),
           ('    <span class="mono">100%</span>', '')])

# I. u16/u17 自检项
rw('u16.html', [
 ('<div class="sec">自检明细</div>', '<div class="sec">自检项</div>'),
 ('<div><span class="err-t">✗</span> 外部参照未绑定</div>', '<div><span class="mono">01_总平面图_A1.pdf</span>：<span class="err-t">✗</span> 外部参照未绑定（COURTYARD_1998.dwg）</div>'),
 ('<div><span class="err-t">✗</span> 设计说明 86 字</div>', '<div><span class="mono">06_设计说明_A1.pdf</span>：<span class="err-t">✗</span> 正文字数 86/280–320</div>'),
 ('<div><span class="warn-t">⚠</span> 报名表设计顾问栏为空</div>', '<div><span class="mono">报名表.pdf</span>：<span class="warn-t">⚠</span> 设计顾问栏为空（选填；若与图签同时留空，视为一致）</div>'),
 ('<div><span class="err-t">✗</span> 字体未嵌入</div>', '<div>字体：<span class="err-t">✗</span> 3 处未嵌入</div>'),
 ('<div><span class="warn-t">⚠</span> 文件大小 186MB</div>', '<div>文件大小：<span class="warn-t">⚠</span> 186MB / 200MB</div>'),
])
rw('u17.html', [('<div class="sec">自检明细</div>', '<div class="sec">自检项</div>')])

# J. u19-u22 背景页
for f in ['u19.html','u20.html','u21.html','u22.html']:
    rw(f, [('<div>自检：✓ 全部阻塞项已通过。可以提交。</div>', '<div>✓ 全部阻塞项已通过。可以提交。</div>')])

# -*- coding: utf-8 -*-
import io, os
D = r'D:\拾光集_CH04\chapters\04-第七版\design'
def rw(name, fn):
    p = os.path.join(D, name)
    s = io.open(p, encoding='utf-8').read()
    s2 = fn(s)
    io.open(p, 'w', encoding='utf-8', newline='').write(s2)
    print(name, 'changed' if s2 != s else 'NOCHANGE')

def fix_drive_css(s):
    return s.replace(u'.drive{display:flex;height:100%}', u'.drive{display:flex;height:100%;position:relative}')
rw('base.css', fix_drive_css)

# u10：把提示气泡移到 .drive 下，避免被目录树裁切；并补属性卡
def fix_u10(s):
    tip = u'<div class="tip" style="left:200px;top:150px">文件夹已改名</div>'
    s = s.replace(tip, u'')
    s = s.replace(u'<div class="drive">', u'<div class="drive">' + u'<div class="tip" style="left:190px;top:146px">文件夹已改名</div>')
    old = u'''<div class="panel-hd"><span class="ico clock"></span>最近活动</div>
        <div class="panel-bd scroll">
          <div class="lrow" style="padding-left:0;padding-right:0">'''
    new = u'''<div class="panel-hd"><span class="ico clock"></span>最近活动</div>
        <div class="panel-bd scroll">
          <div class="sec">属性</div>
          <div class="kv"><span class="k">名称</span><span class="v mono" style="font-size:20px">1998 年旧方案.pdf</span></div>
          <div class="kv" style="border:none"><span class="k">位置</span><span class="v mono" style="font-size:20px">04_参考/1998</span></div>
          <div class="sec" style="margin-top:20px">最近活动</div>
          <div class="lrow" style="padding-left:0;padding-right:0">'''
    s = s.replace(old, new)
    return s
rw('u10.html', fix_u10)

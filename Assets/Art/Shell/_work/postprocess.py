# -*- coding: utf-8 -*-
import json, os
from PIL import Image

ART = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ART, 'src')
WORK = os.path.join(ART, '_work')

def load_prompts():
    p = {}
    for fn in ('generate_request.json', 'generate_request_retry01.json'):
        path = os.path.join(WORK, fn)
        if not os.path.exists(path):
            continue
        with open(path, 'r', encoding='utf-8') as f:
            for item in json.load(f)['requests']:
                p[item['output_file']] = item['prompt']
    return p

PROMPTS = load_prompts()

jobs = [
    {"file": "hall_hero.jpg",  "src_name": "hall_hero.png",  "node_id": "471427790610863", "max_edge": 2560, "prompt_key": "hall_hero.png"},
    {"file": "cover_ch01.jpg",  "src_name": "cover_ch01.png",  "node_id": "471428384793567", "max_edge": 1600, "prompt_key": "cover_ch01_v2.png"},
    {"file": "cover_ch02.jpg",  "src_name": "cover_ch02.png",  "node_id": "471427738493229", "max_edge": 1600, "prompt_key": "cover_ch02.png"},
]

manifest = []
for job in jobs:
    src_path = os.path.join(SRC, job["src_name"])
    im = Image.open(src_path)
    im = im.convert('RGB')
    w, h = im.size
    long_edge = max(w, h)
    if long_edge > job["max_edge"]:
        scale = job["max_edge"] / float(long_edge)
        nw, nh = int(round(w * scale)), int(round(h * scale))
        im = im.resize((nw, nh), Image.LANCZOS)
    out_path = os.path.join(ART, job["file"])
    im.save(out_path, 'JPEG', quality=88, subsampling=0, optimize=True)
    check = Image.open(out_path)
    manifest.append({
        "file": job["file"],
        "src": "src/" + job["src_name"],
        "prompt": PROMPTS.get(job["prompt_key"], ""),
        "node_id": job["node_id"],
        "width": check.size[0],
        "height": check.size[1],
        "bytes": os.path.getsize(out_path),
    })
    print("OK", job["file"], check.size, os.path.getsize(out_path))

with open(os.path.join(ART, 'manifest.json'), 'w', encoding='utf-8') as f:
    json.dump(manifest, f, ensure_ascii=False, indent=2)
print("manifest written")

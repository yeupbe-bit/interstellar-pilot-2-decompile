import re, json, pickle, sys

DUMP = 'apk/lib/arm64-v8a/dump.cs'

def parse():
    txt = open(DUMP, encoding='utf-8-sig', errors='replace').read()
    lines = txt.splitlines()
    imgs = {}
    for m in re.finditer(r'// Image (\d+): (.+) - (\d+)', txt[:6000]):
        imgs[int(m.group(3))] = (m.group(2), int(m.group(1)))
    starts = sorted(imgs)
    def img_of(tdi):
        best = starts[0]
        for s in starts:
            if s <= tdi: best = s
            else: break
        return imgs[best][0]

    classes = []
    cur = None
    ns = ''
    section = None
    pending = None  # (rva, sig)
    i = 0
    n = len(lines)
    attr = []
    while i < n:
        line = lines[i]
        s = line.strip()
        if s.startswith('// Namespace:'):
            ns = s[len('// Namespace:'):].strip()
            i += 1
            continue
        m = re.match(r'^(.*?)// TypeDefIndex: (\d+)\s*$', line)
        if m and cur is None and not line.startswith('\t'):
            hdr = m.group(1).strip()
            tdi = int(m.group(2))
            cur = {
                'image': img_of(tdi), 'ns': ns, 'tdi': tdi, 'header': hdr,
                'attrs': attr, 'fields': [], 'properties': [], 'methods': [],
                'kind': 'enum' if re.search(r'\benum\b', hdr) else
                        'interface' if re.search(r'\binterface\b', hdr) else
                        'struct' if re.search(r'\bstruct\b', hdr) else 'class',
            }
            attr = []
            section = None
            i += 1
            if i < n and lines[i].strip() == '{':
                i += 1
            elif i < n and lines[i].strip() == '{}':
                classes.append(cur)
                cur = None
                section = None
                i += 1
                continue
            continue
        if cur is not None:
            if line == '}':
                classes.append(cur)
                cur = None
                section = None
                i += 1
                continue
            if s.startswith('[') and not line.startswith('\t'):
                attr.append(s)
                i += 1
                continue
            if s in ('// Fields', '// Properties', '// Methods', '// Nested types'):
                section = s
                i += 1
                continue
            if section == '// Fields':
                if s and not s.startswith('//'):
                    cur['fields'].append(s)
                i += 1
                continue
            if section == '// Properties':
                if s and not s.startswith('//'):
                    cur['properties'].append(s)
                i += 1
                continue
            if section == '// Methods':
                mr = re.match(r'^\s*// RVA: (\S+) Offset: (\S+)', line)
                if mr:
                    pending = {'rva': int(mr.group(1), 16) if mr.group(1).startswith('0x') else int(mr.group(1)),
                               'gen': []}
                    i += 1
                    # signature line(s)
                    sig = ''
                    while i < n:
                        sl = lines[i].strip()
                        if not sl:
                            i += 1
                            continue
                        if sl.startswith('//'):
                            break
                        sig += (' ' if sig else '') + sl
                        i += 1
                        # signature ends with { } or ; (abstract)
                        if sl.endswith('{ }') or sl.endswith(';') or sl.endswith('}'):
                            break
                    pending['sig'] = sig
                    cur['methods'].append(pending)
                    continue
                if s.startswith('/* GenericInstMethod'):
                    i += 1
                    while i < n and '*/' not in lines[i]:
                        gl = lines[i]
                        gr = re.search(r'\|-RVA: (0x[0-9A-Fa-f]+)', gl)
                        if gr and pending is not None:
                            r = int(gr.group(1), 16)
                            nm = ''
                            if i + 1 < n:
                                nm = lines[i+1].strip().lstrip('|-').strip()
                            pending['gen'].append({'rva': r, 'name': nm})
                        i += 1
                    i += 1
                    continue
                i += 1
                continue
            i += 1
            continue
        else:
            if s.startswith('['):
                attr.append(s)
            i += 1
    return classes, imgs

if __name__ == '__main__':
    classes, imgs = parse()
    game_prefixes = ('Pixelfactor', 'Assembly-CSharp')
    game = [c for c in classes if c['image'].startswith(game_prefixes)]
    print('classes total', len(classes), 'game', len(game), 'images', len(imgs))
    from collections import Counter
    print(Counter(c['image'] for c in game))
    print('game methods', sum(len(c['methods']) for c in game),
          'with rva', sum(1 for c in game for m in c['methods'] if m['rva'] > 0),
          'gen', sum(len(m['gen']) for c in game for m in c['methods']))
    # anomalies
    bad = [c for c in game if not c['header']]
    print('bad headers', len(bad))
    print('sample kinds', Counter(c['kind'] for c in game))
    # dup class names per image+ns
    names = Counter((c['image'], c['ns'], c['header'].split('//')[0].strip()) for c in game)
    dups = [k for k, v in names.items() if v > 1]
    print('dups', len(dups), dups[:5])
    pickle.dump((classes, imgs), open('dump_parsed.pkl', 'wb'))

#!/usr/bin/env python3
"""Generate C#-like pseudocode files for all game-assembly classes."""
import os, sys, re, json, time, pickle, traceback, shutil
from collections import Counter, OrderedDict
sys.path.insert(0, '.')
from parse_dump import parse
from lifter import Data, Lifter

GAME_PREFIXES = ('Pixelfactor', 'Assembly-CSharp')
OUT_ROOT = 'out/decompiled'
MANIFEST = 'out/manifest.json'

def safe_name(n):
    return re.sub(r'[<>:"/\\|?*]', '_', n).strip() or '_'

def field_map(c):
    fields = {}
    for f in c['fields']:
        m = re.search(r'([A-Za-z_<][A-Za-z0-9_<>]*)\s*;\s*//\s*0x([0-9A-Fa-f]+)', f)
        if m:
            fields[int(m.group(2), 16)] = m.group(1)
    return fields

def clean_header(header):
    h = re.sub(r'\s*//\s*TypeDefIndex:\s*\d+\s*$', '', header).strip()
    return h

def class_display_name(c):
    return clean_header(c['header'])

def file_stem(c):
    hdr = clean_header(c['header'])
    m = re.search(r'\b(class|struct|interface|enum)\s+(.+?)(\s*:\s*|$)', hdr)
    name = m.group(2).strip() if m else re.sub(r'[^A-Za-z0-9_.<>]', '_', hdr)[:60]
    name = re.sub(r'<[^>]*>', '', name)
    return safe_name(name)

def emit_method_body(lines, rva, sig, lf, indent='        '):
    sig_clean = re.sub(r'\s*\{\s*\}\s*$', '', sig.strip())
    sig_clean = re.sub(r'\s*;\s*$', '', sig_clean)
    out = []
    out.append('%s// RVA: 0x%X Offset: 0x%X' % (indent, rva, rva))
    out.append('%s%s' % (indent, sig_clean))
    out.append('%s{' % indent)
    try:
        body, nins = lf.lift(rva, sig)
        err = None
    except Exception as e:
        body, nins, err = ['// [lifter error: %s]' % e], 0, e
    for ln in body:
        out.append(indent + '    ' + ln)
    out.append('%s}' % indent)
    return out, nins, err

def main():
    t0 = time.time()
    if os.path.isdir('out'):
        shutil.rmtree('out')
    os.makedirs(OUT_ROOT)
    classes, imgs = parse()
    game = [c for c in classes if c['image'].startswith(GAME_PREFIXES)]
    print('game classes', len(game), flush=True)
    d = Data()
    print('data loaded %.1fs' % (time.time() - t0), flush=True)
    stats = OrderedDict()
    errors = []
    total_methods = 0
    total_rva = 0
    total_gen = 0
    total_bodies = 0
    total_insns = 0
    method_rows = []
    for ci, c in enumerate(game):
        asm = c['image']
        asm_dir = safe_name(asm[:-4] if asm.endswith('.dll') else asm)
        ns = c['ns'] or ''
        ns_dir = os.path.join(*ns.split('.')) if ns else '_Global'
        stem = file_stem(c)
        outdir = os.path.join(OUT_ROOT, asm_dir, ns_dir)
        os.makedirs(outdir, exist_ok=True)
        path = os.path.join(outdir, stem + '.cs')
        # avoid collisions within same namespace+assembly (should not happen)
        if os.path.exists(path):
            base, ext = os.path.splitext(path)
            k = 2
            while os.path.exists('%s_%d%s' % (base, k, ext)):
                k += 1
            path = '%s_%d%s' % (base, k, ext)
        st = stats.setdefault(asm, Counter())
        st['classes'] += 1
        hdr = clean_header(c['header'])
        lf = Lifter(d, field_map(c), hdr)
        L = []
        L.append('// ============================================================================')
        L.append('// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)')
        L.append('// Assembly: %s' % asm)
        L.append('// Namespace: %s' % (ns if ns else '(global)'))
        L.append('// TypeDefIndex: %d' % c['tdi'])
        L.append('// ============================================================================')
        if ns:
            L.append('namespace %s' % ns)
            L.append('{')
            ind = '    '
        else:
            ind = ''
        for attr in c.get('attrs', []):
            L.append(ind + attr)
        L.append('%s%s' % (ind, hdr))
        L.append(ind + '{')
        inner = ind + '    '
        # fields
        if c['fields']:
            L.append(inner + '// ---- Fields ----')
            for f in c['fields']:
                L.append(inner + f)
            L.append('')
        if c['properties']:
            L.append(inner + '// ---- Properties ----')
            for p in c['properties']:
                L.append(inner + p)
            L.append('')
        # methods
        if c['methods']:
            L.append(inner + '// ---- Methods ----')
        for meth in c['methods']:
            st['methods'] += 1
            total_methods += 1
            rva = meth['rva']
            sig = meth['sig']
            sig_clean = re.sub(r'\s*\{\s*\}\s*$', '', sig.strip())
            sig_clean = re.sub(r'\s*;\s*$', '', sig_clean)
            L.append('')
            if rva > 0:
                st['rva'] += 1
                total_rva += 1
                mb, nins, err = emit_method_body([], rva, sig, lf, inner)
                if err:
                    errors.append({'class': hdr, 'sig': sig, 'rva': hex(rva), 'error': str(err)})
                    st['errors'] += 1
                L.extend(mb)
                st['bodies'] += 1
                total_bodies += 1
                total_insns += nins
                method_rows.append((asm, ns, hdr, sig_clean, rva, nins, 'primary'))
            else:
                if sig.strip().endswith(';'):
                    L.append(inner + sig.strip())
                else:
                    L.append(inner + sig_clean + ' { /* no native body (RVA: -1) */ }')
            # generic instantiations
            for g in meth.get('gen', []):
                grva = g['rva']
                gname = g.get('name') or ''
                if grva <= 0:
                    continue
                st['gen'] += 1
                total_gen += 1
                L.append('')
                L.append(inner + '// GenericInstMethod: %s' % gname)
                mb, nins, err = emit_method_body([], grva, sig, lf, inner)
                if err:
                    errors.append({'class': hdr, 'sig': sig, 'rva': hex(grva), 'error': str(err), 'generic': gname})
                    st['errors'] += 1
                L.extend(mb)
                st['bodies'] += 1
                total_bodies += 1
                total_insns += nins
                method_rows.append((asm, ns, hdr, sig_clean, grva, nins, 'generic:' + gname))
        L.append(ind + '}')
        if ns:
            L.append('}')
        with open(path, 'w', encoding='utf-8') as f:
            f.write('\n'.join(L) + '\n')
        if (ci + 1) % 200 == 0:
            print('class %d/%d  methods %d  elapsed %.1fs' % (ci + 1, len(game), total_bodies, time.time() - t0), flush=True)
    manifest = {
        'game': 'Interstellar Pilot 2 (Pixelfactor)',
        'platform': 'Android arm64-v8a',
        'metadata_version': 29,
        'game_assemblies': [
            {'assembly': asm, 'classes': stats[asm]['classes'], 'methods_declared': stats[asm]['methods'],
             'methods_with_rva': stats[asm]['rva'], 'generic_instantiations': stats[asm]['gen'],
             'method_bodies_decompiled': stats[asm]['bodies'], 'errors': stats[asm]['errors']}
            for asm in sorted(stats)
        ],
        'totals': {
            'assemblies': len(stats),
            'classes': sum(s['classes'] for s in stats.values()),
            'methods_declared': total_methods,
            'methods_with_rva': total_rva,
            'generic_instantiations': total_gen,
            'method_bodies_decompiled': total_bodies,
            'instructions_lifted': total_insns,
            'errors': len(errors),
        },
        'skipped_assemblies': [
            {'assembly': name, 'reason': 'framework / Unity / third-party assembly (not game code)'}
            for name in sorted(set(v[0] for v in imgs.values()) if False else [])
        ],
        'errors': errors,
    }
    os.makedirs('out', exist_ok=True)
    with open(MANIFEST, 'w', encoding='utf-8') as f:
        json.dump(manifest, f, indent=1)
    # all assemblies summary
    skipped = []
    allnames = sorted(set(v[0] for v in imgs.values()))
    game_names = set(stats)
    for n in allnames:
        if n not in game_names:
            skipped.append(n)
    manifest['skipped_assemblies'] = [
        {'assembly': n, 'reason': 'Unity / .NET / third-party engine library, not game code'} for n in skipped]
    with open(MANIFEST, 'w', encoding='utf-8') as f:
        json.dump(manifest, f, indent=1)
    with open('out/methods.tsv', 'w', encoding='utf-8') as f:
        f.write('assembly\tnamespace\tclass\tsignature\trva\tinstructions\tkind\n')
        for row in method_rows:
            f.write('%s\t%s\t%s\t%s\t0x%X\t%d\t%s\n' % row)
    print('DONE classes=%d bodies=%d errors=%d elapsed=%.1fs' % (
        sum(s['classes'] for s in stats.values()), total_bodies, len(errors), time.time() - t0), flush=True)
    for asm in sorted(stats):
        print(' ', asm, dict(stats[asm]), flush=True)
    if errors:
        print('first errors:', errors[:10], flush=True)

if __name__ == '__main__':
    main()

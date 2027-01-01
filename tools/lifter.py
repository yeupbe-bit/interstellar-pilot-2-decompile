#!/usr/bin/env python3
"""ARM64 IL2CPP method -> C#-like pseudocode lifter (best effort)."""
import json, re, struct, bisect
from capstone import Cs, CS_ARCH_ARM64, CS_MODE_ARM, CS_AC_READ, CS_AC_WRITE
from capstone.arm64 import (ARM64_OP_REG, ARM64_OP_IMM, ARM64_OP_MEM,
                            ARM64_CC_EQ, ARM64_CC_NE, ARM64_CC_HS, ARM64_CC_LO,
                            ARM64_CC_MI, ARM64_CC_PL, ARM64_CC_VS, ARM64_CC_VC,
                            ARM64_CC_HI, ARM64_CC_LS, ARM64_CC_GE, ARM64_CC_LT,
                            ARM64_CC_GT, ARM64_CC_LE, ARM64_CC_AL)
from elftools.elf.elffile import ELFFile

APK = 'apk/'
SO_PATH = APK + 'lib/arm64-v8a/libil2cpp.so'
SCRIPT_PATH = APK + 'lib/arm64-v8a/script.json'

# Known runtime helpers (not present in script.json) and libc imports
KNOWN_HELPERS = {
    0xB0E958: ('IL2CPP_RUNTIME_CLASS_INIT', 1, True),
    0xB0EA80: ('IL2CPP_RUNTIME_CLASS_INIT_SLOW', 1, True),
    0xB0EBC0: ('IL2CPP_THROW_NULL_REFERENCE', 1, True),
    0xB0E8FC: ('IL2CPP_WRITE_BARRIER', 2, True),
    0xB0B7A8: ('IL2CPP_CHECK_CAST', 2, False),
}
RET_BOOL_HELPERS = {'IL2CPP_CHECK_CAST'}
FLOAT_IMPORTS = {'sinf','cosf','tanf','sqrtf','fabsf','floorf','ceilf','roundf','expf','logf','log10f','atanf','asinf','acosf','sin','cos','sqrt','fabs','powf','atan2f','fmodf','fminf','fmaxf','pow','fmod'}
IMPORT_ARITY = {
    'sinf': (1, True), 'cosf': (1, True), 'tanf': (1, True), 'sqrtf': (1, True),
    'fabsf': (1, True), 'floorf': (1, True), 'ceilf': (1, True), 'roundf': (1, True),
    'expf': (1, True), 'logf': (1, True), 'log10f': (1, True), 'atanf': (1, True),
    'asinf': (1, True), 'acosf': (1, True), 'sin': (1, True), 'cos': (1, True),
    'sqrt': (1, True), 'fabs': (1, True), 'powf': (2, True), 'atan2f': (2, True),
    'fmodf': (2, True), 'fminf': (2, True), 'fmaxf': (2, True), 'pow': (2, True),
    'fmod': (2, True), 'memcpy': (3, False), 'memmove': (3, False), 'memset': (3, False),
    'strlen': (1, True), 'strcmp': (2, True), 'strncmp': (3, True), 'strcpy': (2, True),
    'strncpy': (3, True), 'strcat': (2, True), 'malloc': (1, True), 'free': (1, False),
    'realloc': (2, True), 'calloc': (2, True), 'atoi': (1, True), 'atof': (1, True),
}

class Data:
    def __init__(self):
        self.so = open(SO_PATH, 'rb').read()
        d = json.load(open(SCRIPT_PATH))
        self.methods = {m['Address']: m for m in d['ScriptMethod']}
        self.meta = {x['Address']: x for x in d['ScriptMetadata']}
        self.metam = {x['Address']: x for x in d['ScriptMetadataMethod']}
        self.strings = {x['Address']: x['Value'] for x in d['ScriptString']}
        self.method_addrs = sorted(self.methods)
        f = open(SO_PATH, 'rb')
        elf = ELFFile(f)
        self.reloc = {}
        self.reloc_named = {}
        for secname in ('.rela.dyn', '.rela.plt'):
            sec = elf.get_section_by_name(secname)
            if sec is None:
                continue
            for r in sec.iter_relocations():
                try:
                    a = r['r_addend']
                except Exception:
                    a = 0
                self.reloc[r['r_offset']] = a
                sym = None
                try:
                    if r['r_info_sym']:
                        s = elf.get_section_by_name('.dynsym').get_symbol(r['r_info_sym'])
                        sym = s.name or None
                except Exception:
                    sym = None
                if sym:
                    self.reloc_named[r['r_offset']] = sym
        f.close()
        self.md = Cs(CS_ARCH_ARM64, CS_MODE_ARM)
        self.md.detail = True
        self._import_cache = {}

    def resolve_addr(self, addr):
        if addr is None:
            return None
        if addr in self.strings:
            return cstr(self.strings[addr]) + ' /* string literal */'
        if addr in self.meta:
            return meta_name(self.meta[addr]['Name'])
        if addr in self.metam:
            return meta_method_name(self.metam[addr]['Name'])
        if addr in self.methods:
            return '&' + method_display(self.methods[addr]['Name'])
        return None

    def read_ptr(self, addr):
        if addr in self.reloc:
            return self.reloc[addr]
        if 0 <= addr <= len(self.so) - 8:
            return struct.unpack_from('<Q', self.so, addr)[0]
        return None

    def import_name(self, addr, depth=0):
        """If addr is a PLT stub / import trampoline, return the symbol name."""
        if addr in self._import_cache:
            return self._import_cache[addr]
        res = self._import_name(addr, depth)
        self._import_cache[addr] = res
        return res

    def _import_name(self, addr, depth):
        if depth > 6 or not (0 <= addr < len(self.so) - 16):
            return None
        ins = list(self.md.disasm(self.so[addr:addr + 16], addr))
        if not ins:
            return None
        if ins[0].mnemonic == 'b' and ins[0].operands and ins[0].operands[0].type == ARM64_OP_IMM:
            return self._import_name(ins[0].operands[0].imm, depth + 1)
        if len(ins) >= 4 and ins[0].mnemonic == 'adrp' and ins[1].mnemonic == 'ldr':
            page = ins[0].operands[1].imm
            mem = ins[1].operands[1].mem
            slot = page + mem.disp
            if slot in self.reloc_named:
                return self.reloc_named[slot]
        return None

# ------------------------------------------------------------ formatting helpers
def canon_reg(name):
    if name in ('sp', 'wsp'):
        return 'sp'
    if name in ('xzr', 'wzr'):
        return 'ZERO'
    if name == 'lr':
        return 'x30'
    if name == 'fp':
        return 'x29'
    if name == 'x29':
        return 'x29'
    if name == 'x30':
        return 'x30'
    if name and name[0] in ('x', 'w') and name[1:].isdigit():
        return 'x' + name[1:]
    if name and name[0] in ('s', 'd', 'q', 'v') and name[1:].isdigit():
        return 'f' + name[1:]
    return name

UNIV = {'x%d' % i for i in range(29)} | {'f%d' % i for i in range(16)}

def cstr(s):
    out = s.replace('\\', '\\\\').replace('"', '\\"').replace('\n', '\\n').replace('\r', '\\r').replace('\t', '\\t')
    out = ''.join(c if (c >= ' ' or c in '\t\n\r') else '\\x%02x' % ord(c) for c in out)
    return '"' + out + '"'

def meta_name(n):
    if n.endswith('_TypeInfo'):
        return 'typeof(' + n[:-len('_TypeInfo')] + ')'
    if n.endswith('_var'):
        return 'typevar(' + n[:-4] + ')'
    return 'metadata(' + n + ')'

def meta_method_name(n):
    if n.startswith('Method$'):
        n = n[7:]
    return 'methodof(' + n.replace('$$', '.') + ')'

def method_display(name):
    if '$$' in name:
        t, m = name.split('$$', 1)
        return t + '.' + m if m != '.ctor' else t + '.ctor'
    return name

def parse_signature(sig):
    sig = sig.strip().rstrip(';').strip()
    lp = sig.find(' (')
    if lp < 0:
        lp = sig.find('(')
    if lp < 0:
        return 'void', [], 0
    head = sig[:lp].strip()
    inner = sig[sig.find('(', lp):].rsplit(')', 1)[0][1:]
    params = [p.strip() for p in split_top(inner, ',') if p.strip()]
    arity = 0
    for p in params:
        if re.search(r'MethodInfo\w*\s*\*\s*\w+\s*$', p):
            continue
        arity += 1
    ret = head.split()[0] if head else 'void'
    return ret, params, arity

def split_top(s, sep):
    out, cur, depth = [], '', 0
    for ch in s:
        if ch in '<[(':
            depth += 1
        elif ch in '>])':
            depth -= 1
        if ch == sep and depth == 0:
            out.append(cur); cur = ''
        else:
            cur += ch
    if cur.strip():
        out.append(cur)
    return out

CONDS = {
    ARM64_CC_EQ: 'EQ', ARM64_CC_NE: 'NE', ARM64_CC_HS: 'HS', ARM64_CC_LO: 'LO',
    ARM64_CC_MI: 'MI', ARM64_CC_PL: 'PL', ARM64_CC_VS: 'VS', ARM64_CC_VC: 'VC',
    ARM64_CC_HI: 'HI', ARM64_CC_LS: 'LS', ARM64_CC_GE: 'GE', ARM64_CC_LT: 'LT',
    ARM64_CC_GT: 'GT', ARM64_CC_LE: 'LE', ARM64_CC_AL: 'AL',
}

class Val:
    __slots__ = ('s', 'c')
    def __init__(self, s, c=None):
        self.s = s
        self.c = c
    def __repr__(self):
        return self.s

def fmt_const(v):
    if v is None:
        return '?'
    if -16 < v < 16:
        return str(v)
    return hex(v) if v >= 0 else '-' + hex(-v)

def parse_arg_names(sig_line):
    sig = sig_line.strip()
    lp = sig.find('(')
    rp = sig.rfind(')')
    if lp < 0 or rp < 0:
        return []
    inner = sig[lp + 1:rp].strip()
    if not inner:
        return []
    names = []
    for p in split_top(inner, ','):
        p = p.strip()
        if '=' in p:
            p = p.split('=', 1)[0].strip()
        toks = p.split()
        if not toks:
            continue
        nm = toks[-1]
        if nm.startswith('[') or nm == ')':
            continue
        names.append(nm)
    return names

class Lifter:
    def __init__(self, data, this_fields=None, class_name=''):
        self.d = data
        self.this_fields = this_fields or {}
        self.class_name = class_name

    def disasm(self, rva, limit):
        d = {}
        n = 0
        for ins in self.d.md.disasm(self.d.so[rva:limit], rva):
            d[ins.address] = ins
            n += 1
            if n > 20000:
                break
        return d

    def lift(self, rva, sig_line, method_key=''):
        d = self.d
        ret_type, params, arity = (parse_signature(d.methods[rva]['Signature'])
                                   if rva in d.methods else ('void', [], 0))
        is_void = ret_type == 'void'
        arg_names = parse_arg_names(sig_line)
        head = sig_line.split('(')[0]
        is_static = bool(re.search(r'\bstatic\b', head))
        argregs = {}
        if not is_static:
            argregs['x0'] = 'this'
            for i, nm in enumerate(arg_names, start=1):
                if i <= 7:
                    argregs['x%d' % i] = nm
        else:
            for i, nm in enumerate(arg_names):
                if i <= 7:
                    argregs['x%d' % i] = nm
        idx = bisect.bisect_right(d.method_addrs, rva)
        if idx < len(d.method_addrs):
            nxt = d.method_addrs[idx]
            limit = nxt if 4 <= nxt - rva <= 0x8000 else rva + 0x8000
        else:
            limit = rva + 0x8000
        insns = self.disasm(rva, limit)
        if rva not in insns:
            return ['// failed to disassemble at 0x%X' % rva], 0
        # ---- reachability
        reach = set()
        stack = [rva]
        while stack:
            a = stack.pop()
            if a in reach or a not in insns:
                continue
            reach.add(a)
            ins = insns[a]
            m = ins.mnemonic
            tgt = branch_target(ins)
            if tgt is not None and tgt in insns:
                stack.append(tgt)
            if not is_uncond_end(m):
                na = a + 4
                if na in insns:
                    stack.append(na)
        addrs = sorted(reach)
        # ---- prologue / epilogue saves
        saved = set()
        skip = set()
        seen_real = False
        for a in addrs:
            if a >= rva + 0x60:
                break
            ins = insns[a]
            m = ins.mnemonic
            ops = ins.operands
            if m in ('str', 'stp', 'strb', 'strh') and len(ops) >= 2 and ops[-1].type == ARM64_OP_MEM \
                    and canon_reg(d.md.reg_name(ops[-1].mem.base)) == 'sp':
                regs = [canon_reg(d.md.reg_name(o.reg)) for o in ops[:-1] if o.type == ARM64_OP_REG]
                if regs and all((r.startswith('x') and r[1:].isdigit() and int(r[1:]) >= 19) or
                                (r.startswith('f') and r[1:].isdigit() and 8 <= int(r[1:]) <= 15) for r in regs):
                    saved.update(regs); skip.add(a); continue
            if m == 'sub' and ops and ops[0].type == ARM64_OP_REG and canon_reg(d.md.reg_name(ops[0].reg)) == 'sp':
                skip.add(a); continue
            if m in ('mov', 'add', 'orr') and ops and ops[0].type == ARM64_OP_REG and \
                    canon_reg(d.md.reg_name(ops[0].reg)) == 'x29':
                skip.add(a); continue
            if m in ('nop', 'bti', 'hint'):
                skip.add(a); continue
            if seen_real:
                break
            seen_real = True
        for a in addrs:
            if a in skip:
                continue
            ins = insns[a]
            m = ins.mnemonic
            ops = ins.operands
            if m in ('ldp', 'ldr', 'ldrb', 'ldrh') and ops and ops[0].type == ARM64_OP_REG and ops[-1].type == ARM64_OP_MEM \
                    and canon_reg(d.md.reg_name(ops[-1].mem.base)) == 'sp':
                regs = [canon_reg(d.md.reg_name(o.reg)) for o in ops[:-1] if o.type == ARM64_OP_REG]
                if regs and all(r in saved for r in regs):
                    skip.add(a)
            if m == 'add' and ops and ops[0].type == ARM64_OP_REG and canon_reg(d.md.reg_name(ops[0].reg)) == 'sp':
                skip.add(a)
        # ---- use/def + liveness
        use = {}; defs = {}
        for a in addrs:
            u, df = insn_use_def(d.md, insns[a], is_void, d)
            use[a] = u; defs[a] = df
        succ = {}
        for a in addrs:
            ins = insns[a]
            m = ins.mnemonic
            ss = []
            t = branch_target(ins)
            if t is not None and t in reach:
                ss.append(t)
            if not is_uncond_end(m):
                if a + 4 in reach:
                    ss.append(a + 4)
            succ[a] = ss
        live_in = {a: set() for a in addrs}
        live_out = {a: set() for a in addrs}
        changed = True
        while changed:
            changed = False
            for a in reversed(addrs):
                out = set()
                for s in succ[a]:
                    out |= live_in[s]
                inn = use[a] | (out - defs[a])
                if out != live_out[a] or inn != live_in[a]:
                    live_out[a] = out; live_in[a] = inn; changed = True
        labels = set()
        for a in addrs:
            t = branch_target(insns[a])
            if t is not None and t in reach:
                labels.add(t)
        # ---- symbolic lift
        regs = {r: Val(nm) for r, nm in argregs.items()}
        slots = {}
        friendly = {}
        def rget(r):
            r = canon_reg(r)
            if r == 'ZERO':
                return Val('0', 0)
            if r in ('sp', 'x29', 'x30'):
                return Val(r)
            v = regs.get(r)
            if v is None:
                return Val(r)
            return v
        def rset(r, val):
            r = canon_reg(r)
            if r not in UNIV:
                return
            if r in friendly and val.s != friendly[r]:
                friendly.pop(r, None)
            regs[r] = val
        lines = []
        last_cmp = {'v': None}
        tmp = [0]
        def newtmp():
            tmp[0] += 1
            return 't%d' % tmp[0]
        def cond(cc):
            return cond_expr(last_cmp['v'], cc)
        def mem_read(ops, width):
            mem = ops[-1].mem
            base = canon_reg(d.md.reg_name(mem.base)) if mem.base else None
            disp = mem.disp
            idxr = canon_reg(d.md.reg_name(mem.index)) if mem.index else None
            bv = rget(base) if base else Val('0', 0)
            if bv.s.startswith('&slot(') and bv.s.endswith(')') and disp == 0 and not idxr:
                return Val(bv.s[6:-1])
            if bv.c is not None and not idxr:
                addr = bv.c + disp
                if addr in d.reloc:
                    addend = d.reloc[addr]
                    res = d.resolve_addr(addend)
                    if res:
                        return Val('&slot(' + res + ')', None)
                    pv = d.read_ptr(addr)
                    if pv is not None:
                        return Val('ptr_%X' % pv)
                res = d.resolve_addr(addr)
                if res:
                    return Val(res)
                return Val('*(0x%X)' % addr)
            if not idxr:
                if base == 'sp':
                    sv = slots.get(('sp', disp))
                    return sv if sv is not None else Val('local_%x' % disp)
                if base == 'x29':
                    sv = slots.get(('x29', disp))
                    return sv if sv is not None else Val('local_b%x' % abs(disp))
                if bv.s == 'this' and disp in self.this_fields:
                    return Val('this.' + self.this_fields[disp])
                off = (' + 0x%X' % disp) if disp > 0 else (' - 0x%X' % -disp) if disp < 0 else ''
                return Val('MEM%s(%s%s)' % (width, bv.s, off))
            iv = rget(idxr)
            return Val('MEM%s(%s[%s]%s)' % (width, bv.s, iv.s, (' + 0x%X' % disp) if disp else ''))
        def mem_read_bump(base_mem, width, delta):
            mem = base_mem.mem
            base = canon_reg(d.md.reg_name(mem.base)) if mem.base else None
            disp = mem.disp + delta
            bv = rget(base) if base else Val('0', 0)
            if bv.c is not None:
                addr = bv.c + disp
                res = d.resolve_addr(addr)
                if res:
                    return Val(res)
                return Val('*(0x%X)' % addr)
            if base == 'sp':
                sv = slots.get(('sp', disp))
                return sv if sv is not None else Val('local_%x' % disp)
            if base == 'x29':
                sv = slots.get(('x29', disp))
                return sv if sv is not None else Val('local_b%x' % abs(disp))
            if bv.s == 'this' and disp in self.this_fields:
                return Val('this.' + self.this_fields[disp])
            off = (' + 0x%X' % disp) if disp > 0 else (' - 0x%X' % -disp) if disp < 0 else ''
            return Val('MEM%s(%s%s)' % (width, bv.s, off))
        def mem_write(ops, value, width):
            mem = ops[-1].mem
            base = canon_reg(d.md.reg_name(mem.base)) if mem.base else None
            disp = mem.disp
            if base == 'sp':
                slots[('sp', disp)] = Val(value.s, value.c)
                lines.append('local_%x = %s;' % (disp, value.s))
                return
            if base == 'x29':
                slots[('x29', disp)] = Val(value.s, value.c)
                lines.append('local_b%x = %s;' % (abs(disp), value.s))
                return
            bv = rget(base) if base else Val('0', 0)
            if bv.c is not None:
                lines.append('*(0x%X) = %s;' % (bv.c + disp, value.s))
                return
            if bv.s == 'this' and disp in self.this_fields:
                lines.append('this.%s = %s;' % (self.this_fields[disp], value.s))
                return
            off = (' + 0x%X' % disp) if disp > 0 else (' - 0x%X' % -disp) if disp < 0 else ''
            lines.append('MEM%s(%s%s) = %s;' % (width, bv.s, off, value.s))
        def mem_write_bump(base_mem, value, width, delta):
            mem = base_mem.mem
            base = canon_reg(d.md.reg_name(mem.base)) if mem.base else None
            disp = mem.disp + delta
            if base == 'sp':
                slots[('sp', disp)] = Val(value.s, value.c)
                lines.append('local_%x = %s;' % (disp, value.s))
                return
            if base == 'x29':
                slots[('x29', disp)] = Val(value.s, value.c)
                lines.append('local_b%x = %s;' % (abs(disp), value.s))
                return
            bv = rget(base) if base else Val('0', 0)
            if bv.c is not None:
                lines.append('*(0x%X) = %s;' % (bv.c + disp, value.s))
                return
            if bv.s == 'this' and disp in self.this_fields:
                lines.append('this.%s = %s;' % (self.this_fields[disp], value.s))
                return
            off = (' + 0x%X' % disp) if disp > 0 else (' - 0x%X' % -disp) if disp < 0 else ''
            lines.append('MEM%s(%s%s) = %s;' % (width, bv.s, off, value.s))
        def edge_assigns(target):
            out = []
            for r in sorted(live_in.get(target, ())):
                v = rget(r)
                if v.s != r:
                    if friendly.get(r) == v.s:
                        continue
                    out.append('%s = %s;' % (r, v.s))
                    if v.s == 'this' or v.s in argregs.values() or v.s in friendly.values():
                        friendly[r] = v.s
            return out
        def apply_label_state(addr):
            for r in live_in.get(addr, ()):
                if r in UNIV:
                    regs[r] = Val(friendly.get(r, r))
        def emit_fallthrough_assigns(nexta):
            if nexta in labels:
                for st in edge_assigns(nexta):
                    lines.append(st)
        def do_branch_cond(c, t):
            if t in insns:
                ass = edge_assigns(t)
                if ass:
                    lines.append('if (%s) {' % c)
                    for st in ass:
                        lines.append('    ' + st)
                    lines.append('    goto L_%X;' % t)
                    lines.append('}')
                else:
                    lines.append('if (%s) goto L_%X;' % (c, t))
            else:
                lines.append('if (%s) goto 0x%X; // outside method' % (c, t))
        def call_info(target):
            m = d.methods.get(target)
            if m:
                ret, params, ar = parse_signature(m['Signature'])
                rr = 'f0' if ret.lower() in ('float', 'single', 'double') else 'x0'
                return method_display(m['Name']), ar, ret == 'void', rr
            if target in KNOWN_HELPERS:
                nm, ar, void = KNOWN_HELPERS[target]
                return nm, ar, void, 'x0'
            imp = d.import_name(target)
            if imp:
                ar, retb = IMPORT_ARITY.get(imp, (1, True))
                return imp, ar, not retb, ('f0' if imp in FLOAT_IMPORTS else 'x0')
            return 'il2cpp_helper_0x%X' % target, 1, True, 'x0'
        def call_args_for(rget, ar, targetname=''):
            if targetname in FLOAT_IMPORTS:
                return [rget('f%d' % i).s for i in range(min(ar, 8))]
            return call_args(rget, ar)
        def strip_slot(s):
            return s[6:-1] if s.startswith('&slot(') and s.endswith(')') else s
        def do_call(name, args, ar, void_ret, live_out, a, retreg='x0'):
            argv = [strip_slot(x) for x in args[:max(0, min(ar, 8))]]
            argstr = ', '.join(argv)
            if not void_ret and retreg in live_out.get(a, set()):
                t = newtmp()
                lines.append('%s = %s(%s);' % (t, name, argstr))
                return t
            lines.append('%s(%s);' % (name, argstr))
            return None
        def clear_caller_saved():
            for rr in ['x0','x1','x2','x3','x4','x5','x6','x7','x8','x9','x10','x11','x12','x13','x14','x15','x16','x17','x18',
                       'f0','f1','f2','f3','f4','f5','f6','f7']:
                regs.pop(rr, None)
                friendly.pop(rr, None)
        for a in addrs:
            ins = insns[a]
            m = ins.mnemonic
            ops = ins.operands
            if a in labels:
                lines.append('L_%X:' % a)
                apply_label_state(a)
            if a in skip:
                emit_fallthrough_assigns(a + 4)
                continue
            if m in ('nop', 'bti', 'hint', 'dmb', 'dsb', 'isb'):
                pass
            elif m == 'ret':
                if is_void:
                    lines.append('return;')
                else:
                    lines.append('return %s;' % rget('x0').s)
            elif m == 'b':
                t = branch_target(ins)
                if t == a + 4:
                    pass
                elif t in insns:
                    for st in edge_assigns(t):
                        lines.append(st)
                    lines.append('goto L_%X;' % t)
                else:
                    # tail call / import jump
                    nm, ar, void_ret, retreg = call_info(t)
                    args = [strip_slot(x) for x in call_args_for(rget, ar, nm)]
                    argstr = ', '.join(args)
                    if void_ret:
                        lines.append('%s(%s); // tail call' % (nm, argstr))
                        lines.append('return;' if is_void else 'return x0;')
                    else:
                        lines.append('return %s(%s); // tail call' % (nm, argstr))
            elif m.startswith('b.'):
                t = branch_target(ins)
                c = cond(CONDS.get(ins.cc, '?'))
                do_branch_cond(c, t)
                emit_fallthrough_assigns(a + 4)
            elif m in ('cbz', 'cbnz'):
                r = canon_reg(d.md.reg_name(ops[0].reg))
                v = rget(r)
                t = branch_target(ins)
                c = '%s %s 0' % (v.s, '==' if m == 'cbz' else '!=')
                do_branch_cond(c, t)
                emit_fallthrough_assigns(a + 4)
            elif m in ('tbz', 'tbnz'):
                r = canon_reg(d.md.reg_name(ops[0].reg))
                bit = ops[1].imm
                v = rget(r)
                t = branch_target(ins)
                if bit == 0:
                    c = '(%s & 1) %s 0' % (v.s, '==' if m == 'tbz' else '!=')
                else:
                    c = '((%s >> %d) & 1) %s 0' % (v.s, bit, '==' if m == 'tbz' else '!=')
                do_branch_cond(c, t)
                emit_fallthrough_assigns(a + 4)
            elif m == 'bl':
                t = branch_target(ins)
                nm, ar, void_ret, retreg = call_info(t)
                args = call_args_for(rget, ar, nm)
                res = do_call(nm, args, ar, void_ret, live_out, a, retreg)
                clear_caller_saved()
                if res is not None:
                    regs[retreg] = Val(res)
                emit_fallthrough_assigns(a + 4)
            elif m == 'blr':
                r = canon_reg(d.md.reg_name(ops[0].reg))
                tv = rget(r)
                args = call_args(rget, 8)
                t = newtmp()
                lines.append('%s = INDIRECT_CALL(%s)(%s);' % (t, tv.s, ', '.join(args)))
                clear_caller_saved()
                regs['x0'] = Val(t)
                emit_fallthrough_assigns(a + 4)
            elif m == 'br':
                r = canon_reg(d.md.reg_name(ops[0].reg))
                v = rget(r)
                lines.append('goto %s; // indirect jump / switch' % v.s)
            elif m == 'adrp':
                r = canon_reg(d.md.reg_name(ops[0].reg))
                imm = ops[1].imm
                rset(r, Val(hex(imm), imm))
            elif m == 'adr':
                r = canon_reg(d.md.reg_name(ops[0].reg))
                imm = ops[1].imm
                rset(r, Val(hex(imm), imm))
            elif m in ('add', 'adds', 'sub', 'subs'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                if rd == 'sp' or canon_reg(d.md.reg_name(ops[0].reg)) == 'sp':
                    pass
                else:
                    if ops[1].type == ARM64_OP_REG:
                        a1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                    else:
                        a1 = Val(fmt_const(ops[1].imm), ops[1].imm)
                    opch = '+' if m.startswith('add') else '-'
                    if ops[2].type == ARM64_OP_IMM:
                        imm = ops[2].imm
                        # shift/extend operand (op 3)
                        if len(ops) > 3:
                            sh = getattr(ops[3], 'shift', None)
                            if sh is not None:
                                sv = getattr(sh, 'value', 1)
                                try:
                                    if int(sv) > 0:
                                        imm = imm << int(sv)
                                except Exception:
                                    pass
                            ex = getattr(ops[3], 'ext', None)
                            if ex is not None:
                                pass
                        if a1.c is not None:
                            cv = a1.c + imm if opch == '+' else a1.c - imm
                            rset(rd, Val(fmt_const(cv) if cv < 0 else hex(cv), cv))
                            # keep negative as hex? use hex for addresses, decimal small
                            if cv >= 0 and cv < 16:
                                rset(rd, Val(str(cv), cv))
                        else:
                            rset(rd, Val('(%s %s %s)' % (a1.s, opch, fmt_const(imm))))
                    else:
                        b1 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                        ext = ''
                        if len(ops) > 3:
                            ex = getattr(ops[3], 'ext', None)
                            if ex is not None:
                                en = getattr(ex, 'value', None)
                                if en is not None:
                                    ext = ''
                        if a1.c is not None and b1.c is not None:
                            cv = a1.c + b1.c if opch == '+' else a1.c - b1.c
                            rset(rd, Val(hex(cv) if cv >= 16 or cv < 0 else str(cv), cv))
                        else:
                            rset(rd, Val('(%s %s %s)' % (a1.s, opch, b1.s)))
            elif m in ('neg', 'negs', 'mvn'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                a1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                if a1.c is not None:
                    rset(rd, Val(str(-a1.c), -a1.c))
                else:
                    rset(rd, Val('(-%s)' % a1.s))
            elif m in ('mov', 'movz', 'movn', 'movk'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                if ops[1].type == ARM64_OP_IMM:
                    imm = ops[1].imm
                    if m == 'movn':
                        cv = ~imm
                        rset(rd, Val(str(cv), cv))
                    elif m == 'movk':
                        old = rget(rd)
                        sh = 0
                        if len(ops) > 2:
                            shv = getattr(ops[2], 'shift', None)
                            if shv is not None:
                                try:
                                    sh = int(getattr(shv, 'value', shv)) * 16
                                except Exception:
                                    sh = 0
                        imm = ops[1].imm
                        if old.c is not None:
                            cv = (old.c & ~(0xFFFF << sh)) | (imm << sh)
                            rset(rd, Val(hex(cv), cv))
                        else:
                            rset(rd, Val('((%s & ~0x%X) | 0x%X)' % (old.s, 0xFFFF << sh, imm << sh)))
                    else:
                        rset(rd, Val(fmt_const(imm), imm))
                elif ops[1].type == ARM64_OP_REG:
                    r = canon_reg(d.md.reg_name(ops[1].reg))
                    rset(rd, rget(r))
            elif m in ('orr', 'orn', 'and', 'ands', 'eor', 'eon', 'bic', 'bics', 'tst', 'cmp', 'cmn'):
                if m in ('cmp', 'cmn', 'tst'):
                    v1 = rget(canon_reg(d.md.reg_name(ops[0].reg)))
                    if ops[1].type == ARM64_OP_IMM:
                        v2 = Val(fmt_const(ops[1].imm), ops[1].imm)
                    else:
                        v2 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                    if len(ops) > 2 and ops[2].type == 2:
                        pass
                    last_cmp['v'] = (v1.s, v2.s, m)
                else:
                    rd = canon_reg(d.md.reg_name(ops[0].reg))
                    v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                    if ops[2].type == ARM64_OP_IMM:
                        v2 = Val(fmt_const(ops[2].imm), ops[2].imm)
                    else:
                        v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                    opmap = {'orr': '|', 'orn': '| ~', 'and': '&', 'ands': '&', 'eor': '^', 'eon': '^ ~', 'bic': '& ~', 'bics': '& ~'}
                    if m == 'orr' and ops[1].type == ARM64_OP_REG and canon_reg(d.md.reg_name(ops[1].reg)) == 'ZERO':
                        rset(rd, v2)
                    elif v1.c is not None and v2.c is not None and '~' not in opmap[m]:
                        f = {'|': lambda x, y: x | y, '&': lambda x, y: x & y, '^': lambda x, y: x ^ y}[opmap[m]]
                        cv = f(v1.c, v2.c)
                        rset(rd, Val(fmt_const(cv), cv))
                    else:
                        rset(rd, Val('(%s %s %s)' % (v1.s, opmap[m], v2.s)))
            elif m in ('lsl', 'lsr', 'asr', 'ror', 'lslv', 'lsrv', 'asrv', 'rorv'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg))) if ops[1].type == ARM64_OP_REG else Val('?')
                if ops[2].type == ARM64_OP_IMM:
                    v2 = Val(str(ops[2].imm), ops[2].imm)
                else:
                    v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                opch = {'lsl': '<<', 'lsr': '>>', 'asr': '>>s', 'ror': '>>>', 'lslv': '<<', 'lsrv': '>>', 'asrv': '>>s', 'rorv': '>>>'}[m]
                if v1.c is not None and v2.c is not None and v2.c >= 0:
                    try:
                        fx = {'<<': lambda x: x << v2.c, '>>': lambda x: x >> v2.c, '>>s': lambda x: x >> v2.c,
                              '>>>': lambda x: (x & 0xffffffffffffffff) >> v2.c}[opch]
                        cv = fx(v1.c)
                        rset(rd, Val(fmt_const(cv), cv))
                        continue_after = True
                    except Exception:
                        continue_after = False
                    if continue_after:
                        emit_fallthrough_assigns(a + 4)
                        continue
                rset(rd, Val('(%s %s %s)' % (v1.s, opch, v2.s)))
            elif m in ('mul', 'sdiv', 'udiv', 'smull', 'umull'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                opch = {'mul': '*', 'sdiv': '/', 'udiv': '/u', 'smull': '*', 'umull': '*'}[m]
                rset(rd, Val('(%s %s %s)' % (v1.s, opch, v2.s)))
            elif m == 'mneg':
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                rset(rd, Val('-(%s * %s)' % (v1.s, v2.s)))
            elif m in ('madd', 'msub'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                v3 = rget(canon_reg(d.md.reg_name(ops[3].reg)))
                rset(rd, Val('(%s %s (%s * %s))' % (v3.s, '+' if m == 'madd' else '-', v1.s, v2.s)))
            elif m in ('sxtw', 'sxtb', 'sxth', 'uxtw', 'uxtb', 'uxth'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                cast = {'sxtw': '(int)', 'sxtb': '(sbyte)', 'sxth': '(short)', 'uxtw': '(uint)', 'uxtb': '(byte)', 'uxth': '(ushort)'}[m]
                if v1.c is not None:
                    bits = {'sxtw': 32, 'uxtw': 32, 'sxtb': 8, 'uxtb': 8, 'sxth': 16, 'uxth': 16}[m]
                    cv = v1.c & ((1 << bits) - 1)
                    if m.startswith('s') and cv >= (1 << (bits - 1)):
                        cv -= (1 << bits)
                    rset(rd, Val(str(cv), cv))
                else:
                    rset(rd, Val('%s(%s)' % (cast, v1.s)))
            elif m in ('ubfx', 'sbfx', 'ubfiz', 'sbfiz'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                lsb = ops[2].imm if len(ops) > 2 and ops[2].type == ARM64_OP_IMM else 0
                wd = ops[3].imm if len(ops) > 3 and ops[3].type == ARM64_OP_IMM else 0
                mask = (1 << wd) - 1 if wd < 64 else 0xffffffffffffffff
                if m in ('ubfx', 'sbfx'):
                    rset(rd, Val('((%s >> %d) & 0x%X)' % (v1.s, lsb, mask)))
                else:
                    rset(rd, Val('((%s & 0x%X) << %d)' % (v1.s, mask, lsb)))
            elif m in ('csel', 'csinc', 'csinv', 'csneg'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                c = cond(CONDS.get(ins.cc, '?'))
                if m == 'csel':
                    rset(rd, Val('(%s ? %s : %s)' % (c, v1.s, v2.s)))
                elif m == 'csinc':
                    rset(rd, Val('(%s ? %s : (%s + 1))' % (c, v1.s, v2.s)))
                elif m == 'csinv':
                    rset(rd, Val('(%s ? %s : ~%s)' % (c, v1.s, v2.s)))
                else:
                    rset(rd, Val('(%s ? %s : -%s)' % (c, v1.s, v2.s)))
            elif m in ('cset', 'csetm'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                c = cond(CONDS.get(ins.cc, '?'))
                rset(rd, Val('(%s ? %s : 0)' % (c, '1' if m == 'cset' else '-1')))
            elif m in ('cinc', 'cinv', 'cneg'):
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                c = cond(CONDS.get(ins.cc, '?'))
                if m == 'cinc':
                    rset(rd, Val('(%s ? (%s + 1) : %s)' % (c, v1.s, v1.s)))
                elif m == 'cinv':
                    rset(rd, Val('(%s ? ~%s : %s)' % (c, v1.s, v1.s)))
                else:
                    rset(rd, Val('(%s ? -%s : %s)' % (c, v1.s, v1.s)))
            elif m in ('ldr', 'ldrb', 'ldrh', 'ldrsw', 'ldrsb', 'ldrsh', 'ldur', 'ldurb', 'ldurh', 'ldursw', 'ldp', 'ldnp', 'ldpsw'):
                if len(ops) >= 2 and ops[0].type == ARM64_OP_REG and ops[1].type == ARM64_OP_IMM:
                    rd = canon_reg(d.md.reg_name(ops[0].reg))
                    lit = ops[1].imm
                    addend = d.read_ptr(lit)
                    res = d.resolve_addr(addend) if addend is not None else None
                    if res:
                        rset(rd, Val(res))
                    else:
                        rset(rd, Val('*(0x%X)' % lit))
                    emit_fallthrough_assigns(a + 4)
                    continue
                if ops[-1].type != ARM64_OP_MEM:
                    continue
                width = 64
                rn = d.md.reg_name(ops[0].reg)
                if m in ('ldrb', 'ldrsb', 'ldurb'): width = 8
                elif m in ('ldrh', 'ldrsh', 'ldurh'): width = 16
                elif rn.startswith('w'): width = 32
                elif rn.startswith('s'): width = 32
                base_mem = ops[-1]
                if m in ('ldp', 'ldnp', 'ldpsw'):
                    v1 = mem_read([base_mem], width)
                    v2 = mem_read_bump(base_mem, width, 4 if width == 32 else 8)
                    r1 = canon_reg(d.md.reg_name(ops[0].reg)); r2 = canon_reg(d.md.reg_name(ops[1].reg))
                    rset(r1, v1); rset(r2, v2)
                else:
                    rset(canon_reg(d.md.reg_name(ops[0].reg)), mem_read(ops, width))
                if getattr(ins, 'writeback', False):
                    b = canon_reg(d.md.reg_name(base_mem.mem.base))
                    if b in UNIV:
                        bv = rget(b)
                        disp = base_mem.mem.disp
                        post = '], ' in ins.op_str
                        delta = disp if not post else post_index_offset(ins)
                        if bv.c is not None:
                            rset(b, Val(hex(bv.c + delta), bv.c + delta))
                        else:
                            rset(b, Val('(%s + 0x%X)' % (bv.s, delta)))
            elif m in ('str', 'strb', 'strh', 'stur', 'sturb', 'sturh', 'stp', 'stnp'):
                if ops[-1].type != ARM64_OP_MEM:
                    continue
                width = 64
                rn = d.md.reg_name(ops[0].reg)
                if m in ('strb', 'sturb'): width = 8
                elif m in ('strh', 'sturh'): width = 16
                elif rn.startswith('w'): width = 32
                elif rn.startswith('s'): width = 32
                base_mem = ops[-1]
                if m in ('stp', 'stnp'):
                    v1 = rget(canon_reg(rn))
                    v2 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                    w1 = 32 if rn.startswith('w') else 64
                    mem_write([base_mem], v1, w1)
                    mem_write_bump(base_mem, v2, w1, 4 if w1 == 32 else 8)
                else:
                    mem_write(ops, rget(canon_reg(rn)), width)
                if getattr(ins, 'writeback', False):
                    b = canon_reg(d.md.reg_name(base_mem.mem.base))
                    if b in UNIV:
                        bv = rget(b)
                        post = '], ' in ins.op_str
                        delta = base_mem.mem.disp if not post else post_index_offset(ins)
                        if bv.c is not None:
                            rset(b, Val(hex(bv.c + delta), bv.c + delta))
                        else:
                            rset(b, Val('(%s + 0x%X)' % (bv.s, delta)))
            elif m in ('fmov', 'fadd', 'fsub', 'fmul', 'fdiv', 'fneg', 'fabs', 'fsqrt', 'fmax', 'fmin', 'fmaxnm', 'fminnm',
                       'scvtf', 'ucvtf', 'fcvt', 'fcvtzs', 'fcvtzu', 'fcvtns', 'fcvtas', 'frintn', 'frintz', 'frintp', 'frintm'):
                if ops and ops[0].type == ARM64_OP_REG:
                    rd = canon_reg(d.md.reg_name(ops[0].reg))
                    vals = []
                    for o in ops[1:]:
                        if o.type == ARM64_OP_REG:
                            vals.append(rget(canon_reg(d.md.reg_name(o.reg))).s)
                        elif o.type == ARM64_OP_IMM:
                            vals.append(fmt_const(o.imm))
                    if m == 'fmov':
                        rset(rd, Val(vals[0] if vals else '?'))
                    elif m == 'fneg':
                        rset(rd, Val('(-%s)' % vals[0]))
                    elif m == 'fabs':
                        rset(rd, Val('abs(%s)' % vals[0]))
                    elif m == 'fsqrt':
                        rset(rd, Val('sqrt(%s)' % vals[0]))
                    elif m in ('fadd', 'fsub', 'fmul', 'fdiv'):
                        opch = {'fadd': '+', 'fsub': '-', 'fmul': '*', 'fdiv': '/'}[m]
                        rset(rd, Val('(%s %s %s)' % (vals[0], opch, vals[1]) if len(vals) >= 2 else '?'))
                    elif m in ('fmax', 'fmin', 'fmaxnm', 'fminnm'):
                        fn = 'max' if m.startswith('fmax') else 'min'
                        rset(rd, Val('%s(%s, %s)' % (fn, vals[0], vals[1]) if len(vals) >= 2 else '?'))
                    elif m in ('scvtf', 'ucvtf'):
                        rset(rd, Val('(float)(%s)' % (vals[0] if vals else '?')))
                    else:
                        rset(rd, Val('((int)(%s))' % (vals[0] if vals else '?')))
            elif m in ('fcmp', 'fcmpe'):
                v1 = rget(canon_reg(d.md.reg_name(ops[0].reg))) if ops[0].type == ARM64_OP_REG else Val('?')
                v2 = rget(canon_reg(d.md.reg_name(ops[1].reg))) if len(ops) > 1 and ops[1].type == ARM64_OP_REG else Val('0')
                last_cmp['v'] = (v1.s, v2.s, 'fcmp')
            elif m == 'fcsel':
                rd = canon_reg(d.md.reg_name(ops[0].reg))
                v1 = rget(canon_reg(d.md.reg_name(ops[1].reg)))
                v2 = rget(canon_reg(d.md.reg_name(ops[2].reg)))
                c = cond(CONDS.get(ins.cc, '?'))
                rset(rd, Val('(%s ? %s : %s)' % (c, v1.s, v2.s)))
            elif m in ('ldar', 'ldaxr', 'ldxr', 'ldaxp', 'ldxp'):
                if ops and ops[0].type == ARM64_OP_REG and ops[-1].type == ARM64_OP_MEM:
                    rset(canon_reg(d.md.reg_name(ops[0].reg)), mem_read(ops, 64))
            elif m in ('stlr', 'stlxr', 'stxr', 'stlxp', 'stxp'):
                if len(ops) >= 2 and ops[-1].type == ARM64_OP_MEM:
                    src = ops[-2] if m.startswith('st') and len(ops) >= 2 else ops[0]
                    # for stxr/stlxr the first reg is status, source is ops[1]
                    if m in ('stxr', 'stlxr', 'stxp', 'stlxp'):
                        src = ops[1]
                    if src.type == ARM64_OP_REG:
                        mem_write(ops, rget(canon_reg(d.md.reg_name(src.reg))), 64)
            # fallthrough into label for non-branch instructions
            if m not in ('b', 'bl', 'blr', 'br', 'ret') and not m.startswith('b.') and m not in ('cbz', 'cbnz', 'tbz', 'tbnz', 'lsl', 'lsr', 'asr', 'ror', 'lslv', 'lsrv', 'asrv', 'rorv'):
                emit_fallthrough_assigns(a + 4)
        return lines, len(addrs)

def post_index_offset(ins):
    for o in ins.operands:
        if o.type == ARM64_OP_MEM and o.mem.disp:
            return o.mem.disp
    return 0

def call_args(rget, arity=8):
    return [rget('x%d' % i).s for i in range(min(arity, 8))]

def branch_target(ins):
    m = ins.mnemonic
    if m in ('b', 'bl') or m.startswith('b.') or m in ('cbz', 'cbnz'):
        for o in ins.operands:
            if o.type == ARM64_OP_IMM:
                return o.imm
    if m in ('tbz', 'tbnz'):
        if len(ins.operands) > 2 and ins.operands[2].type == ARM64_OP_IMM:
            return ins.operands[2].imm
    return None

def is_uncond_end(m):
    return m in ('b', 'br', 'ret', 'brk', 'hlt', 'udf')

def cond_expr(cmpv, cc):
    if cmpv is None:
        return 'cond_%s' % cc
    lhs, rhs, kind = cmpv
    if kind == 'tst':
        base = '(%s & %s)' % (lhs, rhs)
        return {'EQ': base + ' == 0', 'NE': base + ' != 0'}.get(cc, '(%s) /*%s*/' % (base, cc))
    op = {'EQ': '==', 'NE': '!=', 'GT': '>', 'GE': '>=', 'LT': '<', 'LE': '<=',
          'HI': '>', 'HS': '>=', 'LO': '<', 'LS': '<='}.get(cc)
    if cc in ('MI', 'PL'):
        return '%s %s 0' % (lhs, '<' if cc == 'MI' else '>=')
    if op is None:
        return 'cond_%s(%s, %s)' % (cc, lhs, rhs)
    return '%s %s %s' % (lhs, op, rhs)

def insn_use_def(md, ins, is_void, d):
    m = ins.mnemonic
    ops = ins.operands
    u = set(); df = set()
    def add_u(r):
        r = canon_reg(r)
        if r in UNIV: u.add(r)
    def add_d(r):
        r = canon_reg(r)
        if r in UNIV: df.add(r)
    regs = [o for o in ops if o.type == ARM64_OP_REG]
    for mo in [o for o in ops if o.type == ARM64_OP_MEM]:
        if mo.mem.base: add_u(md.reg_name(mo.mem.base))
        if mo.mem.index: add_u(md.reg_name(mo.mem.index))
    if m == 'bl':
        for i in range(8): u.add('x%d' % i)
        for i in range(19): df.add('x%d' % i)
        for i in range(8): df.add('f%d' % i)
        return u, df
    if m == 'blr':
        for i in range(8): u.add('x%d' % i)
        if regs: add_u(md.reg_name(regs[0].reg))
        for i in range(19): df.add('x%d' % i)
        for i in range(8): df.add('f%d' % i)
        return u, df
    if m == 'ret':
        if not is_void: u.add('x0')
        return u, df
    if m in ('str', 'strb', 'strh', 'stur', 'sturb', 'sturh', 'stp', 'stnp'):
        for r in regs: add_u(md.reg_name(r.reg))
        return u, df
    if m in ('ldr', 'ldrb', 'ldrh', 'ldrsw', 'ldrsb', 'ldrsh', 'ldur', 'ldurb', 'ldurh', 'ldursw',
             'ldar', 'ldaxr', 'ldxr'):
        if regs: add_d(md.reg_name(regs[0].reg))
        return u, df
    if m in ('ldp', 'ldnp', 'ldpsw', 'ldxp', 'ldaxp'):
        for r in regs[:2]: add_d(md.reg_name(r.reg))
        return u, df
    if m in ('b', 'br', 'brk', 'hlt', 'udf', 'nop', 'bti', 'hint', 'dmb', 'dsb', 'isb', 'clrex'):
        return u, df
    if m.startswith('b.') or m in ('cbz', 'cbnz', 'tbz', 'tbnz'):
        for r in regs: add_u(md.reg_name(r.reg))
        return u, df
    if m in ('cmp', 'cmn', 'tst', 'fcmp', 'fcmpe'):
        for r in regs: add_u(md.reg_name(r.reg))
        return u, df
    if m in ('stxr', 'stlxr', 'stxp', 'stlxp'):
        for r in regs: add_u(md.reg_name(r.reg))
        add_d(md.reg_name(regs[0].reg))
        return u, df
    if regs:
        dest = regs[0]
        add_d(md.reg_name(dest.reg))
        for r in regs[1:]:
            add_u(md.reg_name(r.reg))
        if m in ('movk', 'add', 'adds', 'sub', 'subs', 'orr', 'and', 'eor', 'bic', 'orn', 'eon', 'lslv', 'lsrv', 'asrv', 'rorv'):
            add_u(md.reg_name(dest.reg))
    return u, df

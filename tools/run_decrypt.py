#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""命令行整理脚本：把指定文件夹或单个文件交给上层目录的核心组件处理。

用法:
    python run_decrypt.py <文件夹或单个文件> [输出目录]

不写输出目录时: 单个文件 -> 放到文件所在目录; 文件夹 -> 放到该文件夹的上一级目录。
只做本机文件格式整理，需配套桌面客户端已启动并登录。
"""
import os
import shutil
import subprocess
import sys
import tempfile
import threading
import time

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
CORE = os.path.join(ROOT, 'qqmusic_des.exe')
EXTS = ('.mflac', '.mgg')


def target_out_name(name):
    base = os.path.splitext(name)[0]
    ext = os.path.splitext(name)[1].lower()
    if ext == '.mflac':
        return base + '.flac'
    if ext == '.mgg':
        return base + '.ogg'
    return None


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    target = os.path.abspath(sys.argv[1].strip().strip('"'))
    if not os.path.exists(target):
        print('找不到:', target)
        return 1
    if not os.path.isfile(CORE):
        print('缺少核心组件:', CORE)
        return 1
    if len(sys.argv) >= 3:
        outdir = os.path.abspath(sys.argv[2].strip().strip('"'))
    elif os.path.isfile(target):
        outdir = os.path.dirname(target)
    else:
        outdir = os.path.dirname(target.rstrip('\\/'))
    os.makedirs(outdir, exist_ok=True)

    work = tempfile.mkdtemp(prefix='audio_kit_')
    if os.path.isfile(target):
        srcdir = os.path.join(work, 'in')
        os.makedirs(srcdir)
        shutil.copy2(target, os.path.join(srcdir, os.path.basename(target)))
    else:
        srcdir = target

    p = subprocess.Popen([CORE], cwd=work, stdin=subprocess.PIPE,
                         stdout=subprocess.PIPE, stderr=subprocess.STDOUT)

    def feed():
        time.sleep(1.0)
        try:
            p.stdin.write(('n\n' + srcdir + '\n').encode('utf-8'))
            p.stdin.flush()
        except Exception:
            pass

    threading.Thread(target=feed, daemon=True).start()
    for line in p.stdout:
        sys.stdout.write(line.decode('utf-8', 'replace'))
        sys.stdout.flush()
    p.wait()

    odir = os.path.join(work, 'output')
    moved, skipped = 0, 0
    if os.path.isdir(odir):
        for f in os.listdir(odir):
            dest = os.path.join(outdir, f)
            if os.path.exists(dest):
                print('跳过（已存在）:', f)
                skipped += 1
                continue
            shutil.move(os.path.join(odir, f), dest)
            moved += 1
    try:
        shutil.rmtree(work, ignore_errors=True)
    except Exception:
        pass
    print('\n完成：输出 %d 个，跳过 %d 个 -> %s' % (moved, skipped, outdir))
    return 0


if __name__ == '__main__':
    sys.exit(main())

#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""命令行整理脚本（整目录批量版）。

用法:
    python run_batch_decrypt.py <文件夹> [输出目录]

把文件夹里的加密缓存文件批量整理成普通音频文件；不写输出目录时放到该文件夹的上一级目录。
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


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 1
    srcdir = os.path.abspath(sys.argv[1].strip().strip('"'))
    if not os.path.isdir(srcdir):
        print('找不到文件夹:', srcdir)
        return 1
    if not os.path.isfile(CORE):
        print('缺少核心组件:', CORE)
        return 1
    if len(sys.argv) >= 3:
        outdir = os.path.abspath(sys.argv[2].strip().strip('"'))
    else:
        outdir = os.path.dirname(srcdir.rstrip('\\/'))
    os.makedirs(outdir, exist_ok=True)

    names = [f for f in os.listdir(srcdir) if os.path.splitext(f)[1].lower() in EXTS]
    if not names:
        print('这个文件夹里没有待处理文件。')
        return 1
    print('共 %d 个文件待处理，输出到 %s' % (len(names), outdir))

    work = tempfile.mkdtemp(prefix='audio_kit_')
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
    done = 0
    for line in p.stdout:
        s = line.decode('utf-8', 'replace')
        sys.stdout.write(s)
        sys.stdout.flush()
        if '完成' in s and '处理文件' in s:
            done += 1
            print('进度 %d / %d' % (done, len(names)))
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
    print('\n完成：输出 %d 个，跳过 %d 个，总数 %d' % (moved, skipped, len(names)))
    return 0


if __name__ == '__main__':
    sys.exit(main())

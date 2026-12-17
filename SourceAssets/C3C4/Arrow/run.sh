#!/bin/sh
# sh run.sh arrow.py [--quick]
cd "$(dirname "$0")"
"/c/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup --python-exit-code 1 --python "$1" -- "$2" 2>&1 | grep -vE "^Fra:|^Saved|^$|Warning: |^\s*$" | tail -40

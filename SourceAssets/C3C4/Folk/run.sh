#!/bin/sh
# sh run.sh nghe.py [model|all]
cd "$(dirname "$0")"
"/c/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup --python-exit-code 1 --python "$1" -- "$2" "$3" 2>&1 | grep -vE "^Fra:|^Saved|^$|Warning: |Baking|^\s*$" | tail -40

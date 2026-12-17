#!/bin/sh
# sh run.sh build_kit.py | build_rooms.py c3
cd "$(dirname "$0")"
"/c/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup --python "$1" -- "$2" 2>&1 | grep -E "^\[|Error|File|EXPORT R_[RF]"

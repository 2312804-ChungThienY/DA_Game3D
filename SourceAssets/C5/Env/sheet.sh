cd "$(dirname "$0")"; sh run.sh view.py $1 2>&1 | grep -iE "thieu|error"; python -X utf8 -c "
from PIL import Image
D='D:/Phat_trien_game_nang_cao/DA_Game3D_New/DA_Game3D/docs/qa/c5/blender/'
S=Image.new('RGB',(1920,2160))
for i,k in enumerate('K1 K2a K2b K3 K3top K4 K4A K4B'.split()): S.paste(Image.open(D+'env_'+k+'.png').convert('RGB'),(i%2*960,i//2*540))
S.resize((1440,1620)).save(D+'env_sheet.png')"

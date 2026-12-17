import sys; from PIL import Image      # python grid.py out.png cot anh...
o, n = sys.argv[1], int(sys.argv[2]); I = [Image.open(p).convert('RGB') for p in sys.argv[3:]]; w, h = I[0].size; s = Image.new('RGB', (w * n, h * ((len(I) + n - 1) // n)))
for i, m in enumerate(I): s.paste(m.resize((w, h)), (i % n * w, i // n * h))
s.save(o)

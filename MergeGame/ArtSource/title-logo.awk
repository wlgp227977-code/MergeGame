# 시작화면 제목 간판 SVG 생성기: awk -f ArtSource/title-logo.awk > ArtSource/title-logo.svg (시드 고정)
# 글자는 Gill Sans Ultra Bold(윈도우 기본 글꼴)로 쓰고, PNG로 렌더링해 넣는다. SVG 필터를 쓰므로 브라우저로 렌더링한다.
function f(v){ return sprintf("%.1f", v) }
function rnd(a, b){ return a + (b - a) * rand() }
function pos(v){ return v > 0 ? v : 0 }

# 나뭇결 한 줄: 양 끝이 가늘어지는 물결 띠 (ui-board.awk와 같은 터치)
function grain(y, x0, x1, th, amp, ph, color,   x, t, d, n, i) {
  n = int((x1 - x0) / 12); d = ""
  for (i = 0; i <= n; i++) { x = x0 + (x1-x0)*i/n
    d = d (i ? " L" : "M") f(x) "," f(y + amp*sin(x*0.011 + ph)) }
  for (i = n; i >= 0; i--) { x = x0 + (x1-x0)*i/n; t = i/n
    d = d " L" f(x) "," f(y + amp*sin(x*0.011 + ph) + th*pos(sin(3.1416*t))^0.6) }
  printf "      <path fill=\"%s\" d=\"%s Z\"/>\n", color, d
}

# 판자 한 장: 어두운 테두리 → 기본 면(가장자리를 붓처럼 고르지 않게) → 결 → 윗변 밝은 띠 → 못
function plank(id, x0, y0, x1, y1,   c, d, x, k, h, y) {
  c = 10
  printf "  <path fill=\"#6E4524\" d=\"M%s,%s H%s L%s,%s V%s L%s,%s H%s L%s,%s V%s Z\"/>\n", \
    f(x0+c), f(y0), f(x1-c), f(x1), f(y0+c), f(y1-c), f(x1-c), f(y1), f(x0+c), f(x0), f(y1-c), f(y0+c)
  d = "M" f(x0+c+3) "," f(y0+6)
  for (x = x0 + 120; x < x1 - 40; x += 140) d = d " L" f(x) "," f(y0 + rnd(5, 8))
  d = d " L" f(x1-c-3) "," f(y0+6) " L" f(x1-6) "," f(y0+c+4)
  d = d " L" f(x1-rnd(5,8)) "," f((y0+y1)/2) " L" f(x1-6) "," f(y1-c-4) " L" f(x1-c-3) "," f(y1-6)
  for (x = x1 - 120; x > x0 + 40; x -= 140) d = d " L" f(x) "," f(y1 - rnd(5, 8))
  d = d " L" f(x0+c+3) "," f(y1-6) " L" f(x0+6) "," f(y1-c-4) " L" f(x0+rnd(5,8)) "," f((y0+y1)/2) " L" f(x0+6) "," f(y0+c+4) " Z"
  printf "  <path fill=\"#B9773E\" d=\"%s\"/>\n", d
  printf "  <clipPath id=\"%s\"><path d=\"%s\"/></clipPath>\n", id, d
  printf "  <g clip-path=\"url(#%s)\">\n", id
  h = y1 - y0
  # 윗변 밝은 띠 (빛이 위에서 옴)
  printf "      <path fill=\"#D9A066\" d=\"M%s,%s C%s,%s %s,%s %s,%s L%s,%s C%s,%s %s,%s %s,%s Z\"/>\n", \
    f(x0), f(y0+4), f(x0+300), f(y0+2), f(x1-400), f(y0+6), f(x1), f(y0+3), \
    f(x1), f(y0+16), f(x1-500), f(y0+22), f(x0+400), f(y0+14), f(x0), f(y0+20)
  for (k = 0; k < 6; k++) {
    y = y0 + h * rnd(0.25, 0.95)
    grain(y, x0 + rnd(-40, 300), x1 - rnd(-40, 300), rnd(6, 14), rnd(3, 6), rnd(0, 6), "#93592D")
  }
  print "  </g>"
  # 못: 판자 양 끝
  nail(x0 + 30, (y0+y1)/2); nail(x1 - 30, (y0+y1)/2)
}
function nail(x, y) {
  printf "  <circle cx=\"%s\" cy=\"%s\" r=\"9\" fill=\"#6E4524\"/>\n", f(x), f(y)
  printf "  <circle cx=\"%s\" cy=\"%s\" r=\"4\" fill=\"#D9A066\"/>\n", f(x-2), f(y-2)
}

# 잎사귀: 길쭉한 잎 + 밝은 반쪽 + 잎맥
function leaf(x, y, len, ang) {
  printf "  <g transform=\"translate(%s %s) rotate(%s)\">\n", f(x), f(y), f(ang)
  printf "    <path fill=\"#4F8A2E\" d=\"M0,0 C%s,%s %s,%s %s,0 C%s,%s %s,%s 0,0 Z\"/>\n", \
    f(len*0.3), f(-len*0.42), f(len*0.75), f(-len*0.36), f(len), f(len*0.75), f(len*0.30), f(len*0.3), f(len*0.38)
  printf "    <path fill=\"#7CC043\" d=\"M0,0 C%s,%s %s,%s %s,0 C%s,%s %s,%s 0,0 Z\"/>\n", \
    f(len*0.3), f(-len*0.36), f(len*0.72), f(-len*0.30), f(len*0.96), f(len*0.6), f(-len*0.04), f(len*0.3), f(-len*0.02)
  printf "    <path fill=\"#A8E06A\" d=\"M%s,%s C%s,%s %s,%s %s,%s C%s,%s %s,%s %s,%s Z\"/>\n", \
    f(len*0.15), f(-len*0.08), f(len*0.3), f(-len*0.25), f(len*0.55), f(-len*0.24), f(len*0.7), f(-len*0.14), \
    f(len*0.5), f(-len*0.16), f(len*0.32), f(-len*0.14), f(len*0.15), f(-len*0.08)
  printf "    <path fill=\"#4F8A2E\" d=\"M2,1 C%s,%s %s,%s %s,0 C%s,%s %s,%s 2,3 Z\"/>\n", \
    f(len*0.3), f(-len*0.02), f(len*0.6), f(-len*0.01), f(len*0.95), f(len*0.6), f(len*0.03), f(len*0.3), f(len*0.03)
  print "  </g>"
}

# 글자: 그림자 → 두꺼운 외곽선 → 노란 면 → 윗부분 밝은 붓 터치(클립). 표면은 매끈하게(가장자리 흔들림 필터 없음)
function title(id, s, x, y, size, sp,   o) {
  o = size * 0.055
  printf "  <g font-family=\"Gill Sans Ultra Bold, Segoe UI Black, Arial Black\" font-size=\"%s\" text-anchor=\"middle\" letter-spacing=\"%s\">\n", f(size), f(sp)
  printf "    <text x=\"%s\" y=\"%s\" fill=\"#6E4524\" stroke=\"#6E4524\" stroke-width=\"%s\" stroke-linejoin=\"round\">%s</text>\n", f(x), f(y + o*1.4), f(size*0.16), s
  printf "    <text x=\"%s\" y=\"%s\" fill=\"#6E4524\" stroke=\"#6E4524\" stroke-width=\"%s\" stroke-linejoin=\"round\">%s</text>\n", f(x), f(y), f(size*0.13), s
  printf "    <text x=\"%s\" y=\"%s\" fill=\"#E89F2A\">%s</text>\n", f(x), f(y), s
  printf "    <clipPath id=\"%s\"><text x=\"%s\" y=\"%s\">%s</text></clipPath>\n", id, f(x), f(y), s
  printf "    <g clip-path=\"url(#%s)\"><rect x=\"0\" y=\"%s\" width=\"1400\" height=\"%s\" fill=\"#FFC93C\"/>\n", id, f(y - size), f(size*0.72)
  printf "      <path fill=\"#FFE9A8\" d=\"M0,%s C400,%s 900,%s 1400,%s L1400,%s C900,%s 400,%s 0,%s Z\"/></g>\n", \
    f(y-size*0.62), f(y-size*0.68), f(y-size*0.58), f(y-size*0.66), f(y-size*0.56), f(y-size*0.48), f(y-size*0.58), f(y-size*0.52)
  print "  </g>"
}

BEGIN {
  srand(23)
  print "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1400 640\" width=\"1400\" height=\"640\">"
  print "  <!-- 시작화면 제목 간판, 페인팅풍. 1400x640, 배경 투명. 블록·UI 나무 판과 같은 결 터치. -->"
  print "  <!-- 판자: 1 나무 외곽선 #6E4524, 1 나무 #B9773E, 토대 흙 #93592D(결), 나무 밝은 면 #D9A066(윗변·못 머리)."
  print "       글자: UI 강조 #FFC93C, 강조 그늘 #E89F2A(아랫부분), 강조 밝은 면 #FFE9A8(붓 터치), 외곽선 #6E4524."
  print "       잎: 토대 풀 그늘 #4F8A2E, 토대 풀 #7CC043, 배경 아래 #A8E06A. 그림자: 배경 위 #1E2A5A 옅게. -->"
  print "  <defs>"
  print "    <filter id=\"shadow\" x=\"-10%\" y=\"-10%\" width=\"120%\" height=\"130%\"><feGaussianBlur stdDeviation=\"14\"/></filter>"
  print "  </defs>"

  # 간판 그림자
  print "  <path fill=\"#1E2A5A\" opacity=\"0.35\" filter=\"url(#shadow)\" d=\"M110,110 H1310 V600 H110 Z\"/>"

  # 판자 세 장: 길이를 조금씩 엇갈리게
  plank("p1", 96, 74, 1300, 236)
  plank("p2", 80, 242, 1320, 404)
  plank("p3", 104, 410, 1296, 572)

  # 제목 (TitleScreen의 두 줄 그대로)
  title("t1", "Drop &amp; Merge", 700, 214, 112, 4)
  title("t2", "BLOCKS!", 700, 470, 232, 10)

  # 잎사귀: 왼쪽 위, 오른쪽 아래 모서리에 한 줌씩
  leaf(118, 92, 120, -150); leaf(110, 96, 100, -105); leaf(124, 104, 90, 170)
  leaf(1282, 556, 120, 30); leaf(1290, 552, 100, 75); leaf(1276, 546, 90, -10)
  print "</svg>"
}

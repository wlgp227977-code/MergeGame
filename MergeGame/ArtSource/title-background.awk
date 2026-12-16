# 시작화면 배경 SVG 생성기: awk -f ArtSource/title-background.awk > ArtSource/title-background.svg
# 시드 고정: 다시 돌려도 같은 그림. SVG 필터(붓 가장자리·캔버스 결)를 쓰므로 PNG는 브라우저로 렌더링한다.
function f(v){ return sprintf("%.1f", v) }
function rnd(a, b){ return a + (b - a) * rand() }

# 구름 한 덩어리: 아래쪽은 평평하고 위로 몽글몽글한 원을 겹친다.
# 그늘 → 기본 → 밝은 면 순으로 같은 실루엣을 조금씩 위·왼쪽으로 줄여 겹쳐 칠한다.
function puffs(cx, cy, w, h, n, sc, dx, dy, color,   i, t, x, y, r) {
  printf "    <g fill=\"%s\">\n", color
  printf "      <rect x=\"%s\" y=\"%s\" width=\"%s\" height=\"%s\" rx=\"%s\"/>\n", \
    f(cx - w*0.5*sc + dx), f(cy - h*0.28*sc + dy), f(w*sc), f(h*0.34*sc), f(h*0.17*sc)
  for (i = 0; i <= n; i++) {
    t = i / n
    x = cx + (t - 0.5) * w * 0.86 * sc + dx + rnd(-6, 6)
    r = h * (0.20 + 0.36 * sin(3.1416 * t)) * sc * rnd(0.85, 1.15)
    y = cy - h * 0.10 * sc - r * 0.55 + dy
    printf "      <circle cx=\"%s\" cy=\"%s\" r=\"%s\"/>\n", f(x), f(y), f(r)
  }
  print "    </g>"
}
function cloud(cx, cy, w, h,   n, s) {
  n = int(w / (h * 0.45)); if (n < 4) n = 4
  s = rand() * 1000
  print "  <g filter=\"url(#brush)\">"
  srand(s); puffs(cx, cy, w, h, n, 1.00, 0, 0, "#9CC3E6")
  srand(s); puffs(cx, cy, w, h, n, 0.93, -w*0.015, -h*0.10, "#DCEBF6")
  srand(s); puffs(cx, cy, w, h, n, 0.74, -w*0.05, -h*0.24, "#F4F7F9")
  print "  </g>"
  srand(s + 1)
}
# 하늘의 붓 자국: 가로로 길고 흐릿한 띠
function stroke(cx, cy, w, h, color, op) {
  ns++; printf "  <radialGradient id=\"st%d\"><stop offset=\"0\" stop-color=\"%s\" stop-opacity=\"%s\"/><stop offset=\"1\" stop-color=\"%s\" stop-opacity=\"0\"/></radialGradient>\n", ns, color, op, color
  printf "  <ellipse cx=\"%s\" cy=\"%s\" rx=\"%s\" ry=\"%s\" fill=\"url(#st%d)\"/>\n", \
    f(cx), f(cy), f(w/2), f(h/2), ns
}
# 언덕 능선: 완만한 사인 물결로 화면 아래를 채운다
function hill(base, amp, freq, ph, color,   x, d) {
  d = "M0," f(base + amp*sin(ph))
  for (x = 0; x <= 1920; x += 40) d = d " L" x "," f(base + amp*sin(x*freq + ph) + amp*0.35*sin(x*freq*2.7 + ph*1.3))
  d = d " L1920,1120 L0,1120 Z"
  printf "  <path fill=\"%s\" d=\"%s\" filter=\"url(#brush)\"/>\n", color, d
}
# 별: 하늘 위쪽의 작은 네 갈래 반짝임
function star(x, y, s) {
  printf "  <path fill=\"#F4F7F9\" opacity=\"0.85\" d=\"M%s,%s Q%s,%s %s,%s Q%s,%s %s,%s Q%s,%s %s,%s Q%s,%s %s,%s Z\"/>\n", \
    f(x), f(y-s), f(x), f(y), f(x+s), f(y), f(x), f(y), f(x), f(y+s), f(x), f(y), f(x-s), f(y), f(x), f(y), f(x), f(y-s)
}
BEGIN {
  srand(11)
  print "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1920 1080\" width=\"1920\" height=\"1080\">"
  print "  <!-- 시작화면 배경, 페인팅풍. 1920x1080 꽉 찬 그림(투명 없음). -->"
  print "  <!-- 하늘: 배경 위 #1E2A5A → 하늘 중간 #4C86C2 → 배경 중간 #7EC8F0 (붓 자국도 이 색들을 옅게). 구름: 구름 그늘 #9CC3E6, 구름 #DCEBF6, 구름 밝은 면 #F4F7F9."
  print "       언덕: 토대 풀 그늘 #4F8A2E, 토대 풀 #7CC043, 배경 아래 #A8E06A. -->"
  print "  <!-- 가운데 위(제목 판)와 가운데 아래(버튼 줄)는 비워 두고 구름은 좌우 가장자리에 모은다. -->"
  print "  <defs>"
  print "    <linearGradient id=\"sky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\">"
  print "      <stop offset=\"0\" stop-color=\"#1E2A5A\"/>"
  print "      <stop offset=\"0.55\" stop-color=\"#4C86C2\"/>"
  print "      <stop offset=\"0.92\" stop-color=\"#7EC8F0\"/>"
  print "    </linearGradient>"
  print "    <filter id=\"brush\" x=\"-10%\" y=\"-20%\" width=\"120%\" height=\"140%\">"
  print "      <feTurbulence type=\"fractalNoise\" baseFrequency=\"0.022 0.035\" numOctaves=\"3\" seed=\"4\" result=\"n\"/>"
  print "      <feDisplacementMap in=\"SourceGraphic\" in2=\"n\" scale=\"22\" xChannelSelector=\"R\" yChannelSelector=\"G\"/>"
  print "    </filter>"
  print "    <filter id=\"soft\" x=\"-30%\" y=\"-100%\" width=\"160%\" height=\"300%\"><feGaussianBlur stdDeviation=\"18\"/></filter>"
  print "    <filter id=\"canvas\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\">"
  print "      <feTurbulence type=\"fractalNoise\" baseFrequency=\"0.9 0.06\" numOctaves=\"2\" seed=\"9\"/>"
  print "      <feColorMatrix values=\"0 0 0 0 0.12  0 0 0 0 0.16  0 0 0 0 0.35  0 0 0 0.9 -0.35\"/>"
  print "    </filter>"
  print "  </defs>"
  print "  <rect width=\"1920\" height=\"1080\" fill=\"url(#sky)\"/>"

  # 하늘 붓 자국
  stroke(420, 120, 1100, 160, "#4C86C2", 0.35)
  stroke(1500, 210, 1200, 180, "#4C86C2", 0.35)
  stroke(700, 420, 1500, 220, "#7EC8F0", 0.35)
  stroke(1300, 620, 1600, 240, "#DCEBF6", 0.3)

  # 별 (위쪽 남색 하늘에만)
  for (i = 0; i < 14; i++) star(rnd(40, 1880), rnd(20, 260), rnd(5, 11))

  # 먼 구름 (작고 흐리게: 그늘색만 한 겹)
  print "  <g opacity=\"0.55\">"
  cloud(960, 520, 260, 70)
  cloud(1240, 470, 200, 55)
  print "  </g>"

  # 언덕 두 줄
  hill(930, 26, 0.0042, 0.8, "#4F8A2E")
  hill(985, 22, 0.0055, 2.4, "#7CC043")
  hill(1035, 14, 0.0070, 4.1, "#A8E06A")

  # 큰 구름: 왼쪽·오른쪽 가장자리
  cloud(150, 160, 520, 170)
  cloud(1790, 120, 480, 160)
  cloud(90, 560, 620, 230)
  cloud(1850, 520, 600, 240)
  cloud(330, 900, 560, 200)
  cloud(1620, 930, 600, 210)
  cloud(-20, 980, 480, 220)
  cloud(1960, 1000, 460, 220)

  # 캔버스 결 (아주 옅게)
  print "  <rect width=\"1920\" height=\"1080\" filter=\"url(#canvas)\" opacity=\"0.18\"/>"
  print "</svg>"
}

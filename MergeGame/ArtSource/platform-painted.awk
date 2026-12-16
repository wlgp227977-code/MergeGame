# 토대 SVG 생성기: awk -f ArtSource/platform-painted.awk > ArtSource/platform-painted.svg
# 시드(srand)가 고정이라 다시 돌려도 같은 그림이 나온다. 바꾸면 GameConfig.PlatformSurface를 다시 재야 한다.
function r(a,b){ return a + rand()*(b-a) }
function f(v){ return sprintf("%.1f", v) }
function out(col, d){ printf "  <path fill=\"%s\" d=\"%s\"/>\n", col, d }

# 휘어진 잎 한 장: 밑동 (bx, y0), 폭 bw, 높이 h, 기울기 lean(+ 오른쪽, - 왼쪽)
function blade(col, bx, y0, bw, h, lean,   tx, ty) {
  tx = bx + bw/2 + lean; ty = y0 - h
  out(col, "M" f(bx) "," f(y0) \
    " Q" f(bx + lean*0.15) "," f(y0 - h*0.75) " " f(tx) "," f(ty) \
    " Q" f(bx + bw + lean*0.45) "," f(y0 - h*0.45) " " f(bx + bw) "," f(y0) " Z")
}
# 덤불: 잎 n장을 부채꼴로, 바깥 잎일수록 옆으로 많이 휨
function tuft(col, cx, y0, n, hmin, hmax,   i, t, h) {
  for (i = 0; i < n; i++) {
    t = (n == 1) ? r(-0.5,0.5) : (i/(n-1))*2 - 1      # -1 ~ 1
    h = r(hmin, hmax) * (1 - 0.25*t*t)
    blade(col, cx + t*n*4 - 5, y0, r(10,14), h, t*h*r(0.55,0.85) + r(-3,3))
  }
}
# 풀 깔개: 윗면 물결, 아랫자락은 흙 위로 늘어짐
function mat(col, top, by,   x, w, d) {
  d = "M8," f(by)
  x = 8
  while (x < 760) { w = r(18,34); if (x + w > 760) w = 760 - x
    d = d " Q" f(x + w/2) "," f(top - r(2,7)) " " f(x + w) "," f(top + r(-1,2)); x += w }
  d = d " L760," f(by)
  x = 760
  while (x > 8) { w = r(16,34); x -= w; if (x < 8) x = 8
    d = d " Q" f(x + w/2) "," f(by + r(2,14)) " " f(x) "," f(by + r(-6,0)) }
  out(col, d " Z")
}
function blob(col, cx, cy, rx, ry, n,   i, a, d) {
  d = ""
  for (i = 0; i < n; i++) {
    a = 6.2832*i/n + r(-0.2,0.2)
    d = d (i ? " L" : "M") f(cx + cos(a)*rx*r(0.85,1.1)) "," f(cy + sin(a)*ry*r(0.85,1.1))
  }
  out(col, d " Z")
}
function stone(cx, cy, s) {
  blob("#4E4C49", cx, cy, s, s*0.72, 10)
  blob("#8C8A86", cx - s*0.08, cy - s*0.1, s*0.8, s*0.55, 10)
  blob("#B8B4A8", cx - s*0.35, cy - s*0.32, s*0.3, s*0.18, 7)
}
function flower(cx, cy, s,   i, a) {
  out("#4F8A2E", "M" f(cx-1.5) "," f(cy) " Q" f(cx+4) "," f((cy+188)/2) " " f(cx+1) ",188 L" f(cx+4) ",188 Q" f(cx+7) "," f((cy+188)/2) " " f(cx+1.5) "," f(cy) " Z")
  for (i = 0; i < 5; i++) {
    a = 6.2832*i/5 - 1.5708 + r(-0.15,0.15)
    printf "  <circle cx=\"%s\" cy=\"%s\" r=\"%s\" fill=\"#FFFFFF\"/>\n", f(cx + cos(a)*s), f(cy + sin(a)*s), f(s*0.85)
  }
  printf "  <circle cx=\"%s\" cy=\"%s\" r=\"%s\" fill=\"#FFC93C\"/>\n", f(cx), f(cy), f(s*0.7)
}

BEGIN {
  srand(11)
  print "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 768 512\">"
  print "  <!-- 토대(풀밭), 페인팅풍 정면. 철재 블록과 같은 터치: 재료마다 색 3개, 투명도 없음. 배경 투명. -->"
  print "  <!-- 흙: 어두운 #6E4524(1 나무 외곽선) / 기본 #93592D(새 색) / 밝은 #B9773E(1 나무) -->"
  print "  <!-- 풀: 어두운 #4F8A2E(새 색) / 기본 #7CC043(새 색) / 밝은 #A8E06A(배경 아래 연두) -->"
  print "  <!-- 작은 돌: 어두운 #4E4C49(2 돌 외곽선) / 기본 #8C8A86(2 돌) / 밝은 #B8B4A8(3 시멘트) -->"
  print "  <!-- 꽃: 꽃잎 #FFFFFF(작은 하이라이트 예외) / 가운데 #FFC93C(UI 강조) -->"
  print "  <!-- 비율은 기존 Platform.png(1536x1024)와 같음. 윗면(블록이 놓이는 선)은 위에서 35% = y 179. -->"

  print "  <!-- 흙 몸체: 외곽선 -->"
  out("#6E4524", "M12,176 H756 V346 L746,356 H22 L12,346 Z")
  d = "M17,181"
  for (x = 60; x <= 750; x += 55) d = d " L" f(x) "," f(r(180,182))
  d = d " L751,181"
  for (y = 220; y <= 340; y += 40) d = d " L" f(r(750,752)) "," f(y)
  d = d " L743,351"
  for (x = 700; x >= 30; x -= 55) d = d " L" f(x) "," f(r(350,352))
  d = d " L25,351"
  for (y = 330; y >= 200; y -= 40) d = d " L" f(r(16,18)) "," f(y)
  print "  <!-- 흙 기본 면 -->"
  out("#93592D", d " Z")

  print "  <!-- 흙 덩어리 질감: 밝은 면만 -->"
  print "  <clipPath id=\"body\"><path d=\"M17,181 H751 V346 L743,351 H25 L17,346 Z\"/></clipPath>"
  print "  <g clip-path=\"url(#body)\">"
  for (cx = 30; cx < 760; cx += r(90,130)) {
    blob("#B9773E", cx, r(205,228), r(45,70), r(22,32), 14)
    blob("#B9773E", cx + r(40,60), r(290,320), r(35,60), r(20,30), 14)
  }
  print "  </g>"

  print "  <!-- 작은 돌 -->"
  for (cx = r(60,110); cx < 720; cx += r(90,150)) stone(cx, r(235,325), r(12,20))

  print "  <!-- 풀 깔개: 어두운 아랫자락 → 기본 -->"
  mat("#4F8A2E", 176, 204)
  mat("#7CC043", 180, 192)

  print "  <!-- 풀 덤불: 듬성듬성, 잎이 양옆으로 휨. 어두운 뒷줄 → 기본 → 밝은 앞줄 -->"
  for (cx = r(20,40); cx < 750; cx += r(70,120)) tuft("#4F8A2E", cx, 186, int(r(3,6)), 32, 50)
  for (cx = r(35,60); cx < 750; cx += r(80,130)) tuft("#7CC043", cx, 190, int(r(3,5)), 24, 38)
  nf = 0
  for (cx = r(50,80); cx < 740; cx += r(85,135)) {
    tuft("#A8E06A", cx, 192, int(r(2,4)), 16, 28)
    if (rand() < 0.6) flower(cx + r(-6,6), r(158,168), r(5,6.5))
  }
  print "</svg>"
}

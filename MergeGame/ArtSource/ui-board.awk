# UI 나무 판 SVG 생성기: awk -f ArtSource/ui-board.awk > ArtSource/ui-board.svg (시드 고정: 다시 돌려도 같은 그림)
function f(v){ return sprintf("%.1f", v) }
function pos(v){ return v > 0 ? v : 0 }
# 나뭇결 한 줄: 양 끝이 가늘어지는 물결 띠
function grain(y, x0, x1, th, amp, ph,   x, t, d, n, i) {
  n = int((x1 - x0) / 12); d = ""
  for (i = 0; i <= n; i++) { x = x0 + (x1-x0)*i/n
    d = d (i ? " L" : "M") f(x) "," f(y + amp*sin(x*0.018 + ph)) }
  for (i = n; i >= 0; i--) { x = x0 + (x1-x0)*i/n; t = i/n
    d = d " L" f(x) "," f(y + amp*sin(x*0.018 + ph) + th*pos(sin(3.1416*t))^0.6) }
  printf "    <path fill=\"#93592D\" d=\"%s Z\"/>\n", d
}
BEGIN {
  print "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 192\">"
  print "  <!-- UI 나무 판 (점수·높이 텍스트 뒤 배경판), 페인팅풍 정면. 블록·토대와 같은 터치. 배경 투명. -->"
  print "  <!-- 색 3개만 사용, 투명도 없음 (모두 팔레트 표에 있는 색):"
  print "       외곽선  #6E4524 (1 나무 외곽선)"
  print "       기본 면 #B9773E (1 나무)"
  print "       나뭇결  #93592D (토대 흙) -->"
  print "  <!-- 가운데(글자 자리)는 결을 적게 두어 텍스트가 잘 읽히게 함. 판자 이음새·균열은 그리지 않음. -->"
  print "  <!-- 가로로 늘려 쓰기 좋게 결은 가로 방향, 모서리 모따기 12 -->"
  print "  <path fill=\"#6E4524\" d=\"M20,8 H492 L504,20 V172 L492,184 H20 L8,172 V20 Z\"/>"
  print "  <path fill=\"#B9773E\" d=\"M22,14 L120,13 L260,15 L400,13 L490,14 L498,22 L497,90 L499,170 L490,178 L380,179 L240,177 L100,179 L22,178 L14,170 L15,100 L13,22 Z\"/>"
  print "  <clipPath id=\"face\"><path d=\"M22,14 H490 L498,22 V170 L490,178 H22 L14,170 V22 Z\"/></clipPath>"
  print "  <g clip-path=\"url(#face)\">"
  grain(14, 10, 320, 16, 4, 0.0)
  grain(26, 200, 502, 12, 4, 1.3)
  grain(46, 10, 190, 9, 3, 2.1)
  grain(56, 300, 502, 8, 4, 0.7)
  grain(98, 30, 250, 6, 3, 1.9)
  grain(134, 10, 320, 10, 4, 2.6)
  grain(140, 420, 502, 9, 3, 0.4)
  grain(158, 10, 502, 22, 4, 1.1)
  print "    <path fill=\"#93592D\" d=\"M292,99 C330,97 340,83 372,83 C404,83 414,97 452,99 C414,101 404,90 372,90 C340,90 330,101 292,99 Z\"/>"
  print "    <path fill=\"#93592D\" d=\"M288,129 C328,127 340,140 372,140 C404,140 416,127 456,129 C416,132 404,148 372,148 C340,148 328,132 288,129 Z\"/>"
  print "  </g>"
  print "  <!-- 옹이: 결 바깥 고리 → 기본 면 → 가운데 -->"
  print "  <ellipse cx=\"372\" cy=\"112\" rx=\"30\" ry=\"15\" fill=\"#93592D\"/>"
  print "  <ellipse cx=\"372\" cy=\"112\" rx=\"21\" ry=\"9\" fill=\"#B9773E\"/>"
  print "  <ellipse cx=\"373\" cy=\"112\" rx=\"9\" ry=\"4\" fill=\"#93592D\"/>"
  print "</svg>"
}

# 시작화면 버튼 배경 SVG 생성기: awk -f ArtSource/title-button.awk > ArtSource/title-button.svg (시드 고정)
# 글자는 넣지 않는다(Unity에서 버튼 이름을 위에 올림). 9-slice로 늘려 쓰기 좋게 꾸밈은 네 모서리 안(26px)에만 둔다.
function f(v){ return sprintf("%.1f", v) }
function rnd(a, b){ return a + (b - a) * rand() }
function pos(v){ return v > 0 ? v : 0 }

# 나뭇결 한 줄 (ui-board.awk·title-logo.awk와 같은 터치)
function grain(y, x0, x1, th, amp, ph, color,   x, t, d, n, i) {
  n = int((x1 - x0) / 10); d = ""
  for (i = 0; i <= n; i++) { x = x0 + (x1-x0)*i/n
    d = d (i ? " L" : "M") f(x) "," f(y + amp*sin(x*0.02 + ph)) }
  for (i = n; i >= 0; i--) { x = x0 + (x1-x0)*i/n; t = i/n
    d = d " L" f(x) "," f(y + amp*sin(x*0.02 + ph) + th*pos(sin(3.1416*t))^0.6) }
  printf "    <path fill=\"%s\" d=\"%s Z\"/>\n", color, d
}
function nail(x, y) {
  printf "  <circle cx=\"%s\" cy=\"%s\" r=\"6\" fill=\"#6E4524\"/>\n", f(x), f(y)
  printf "  <circle cx=\"%s\" cy=\"%s\" r=\"2.6\" fill=\"#D9A066\"/>\n", f(x-1.5), f(y-1.5)
}

BEGIN {
  srand(31)
  W = 720; H = 144
  print "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 720 144\" width=\"720\" height=\"144\">"
  print "  <!-- 시작화면 버튼 배경, 페인팅풍. 720x144(게임 버튼 360x72의 2배), 배경 투명, 글자 없음. -->"
  print "  <!-- 나무 틀: 1 나무 외곽선 #6E4524, 1 나무 #B9773E, 토대 흙 #93592D(결). 안쪽 판: 나무 밝은 면 #D9A066, 결 #B9773E. -->"
  print "  <!-- 9-slice 테두리 26px 안에 틀과 못을 모두 넣어 가로로 늘려도 모서리가 찌그러지지 않게 함. 투명도 없음. -->"

  # 1. 바깥 외곽선 (모따기 10)
  print "  <path fill=\"#6E4524\" d=\"M10,2 H710 L718,10 V134 L710,142 H10 L2,134 V10 Z\"/>"
  # 2. 나무 틀 면
  print "  <path fill=\"#B9773E\" d=\"M12,7 L240,6 L480,8 L708,7 L713,12 L712,72 L713,132 L708,137 L480,136 L240,138 L12,137 L7,132 L8,72 L7,12 Z\"/>"
  # 틀의 결과 윗변 밝은 띠
  print "  <clipPath id=\"frame\"><path d=\"M12,7 H708 L713,12 V132 L708,137 H12 L7,132 V12 Z\"/></clipPath>"
  print "  <g clip-path=\"url(#frame)\">"
  print "    <path fill=\"#D9A066\" d=\"M0,8 C200,7 500,9 720,7 L720,12 C500,14 200,12 0,13 Z\"/>"
  grain(15, 20, 380, 4, 1.5, 0.3, "#93592D")
  grain(16, 400, 700, 3, 1.5, 2.1, "#93592D")
  print "    <path fill=\"#93592D\" d=\"M0,126 C200,127 500,125 720,126 L720,140 L0,140 Z\"/>"
  grain(130, 30, 330, 3, 1, 1.2, "#6E4524")
  grain(131, 360, 690, 3, 1, 3.0, "#6E4524")
  print "  </g>"
  # 3. 안쪽 판: 틀보다 한 단 들어간 홈(외곽선색) → 밝은 판
  print "  <path fill=\"#6E4524\" d=\"M27,21 H693 L699,27 V117 L693,123 H27 L21,117 V27 Z\"/>"
  print "  <path fill=\"#D9A066\" d=\"M29,25 L200,24 L420,26 L691,25 L695,29 L694,72 L695,115 L691,119 L460,118 L240,120 L29,119 L25,115 L26,72 L25,29 Z\"/>"
  print "  <clipPath id=\"panel\"><path d=\"M29,25 H691 L695,29 V115 L691,119 H29 L25,115 V29 Z\"/></clipPath>"
  print "  <g clip-path=\"url(#panel)\">"
  # 안쪽 판 위쪽 그늘(홈 깊이) — 판이 틀보다 들어가 보이게
  print "    <path fill=\"#B9773E\" d=\"M0,25 H720 V31 C500,33 200,30 0,32 Z\"/>"
  # 가운데(글자 자리)는 결을 옅고 적게
  grain(46, 40, 300, 2, 2, 0.5, "#B9773E")
  grain(58, 420, 690, 3, 2, 1.7, "#B9773E")
  grain(96, 30, 260, 4, 2, 2.4, "#B9773E")
  grain(104, 380, 680, 4, 2, 0.9, "#B9773E")
  print "  </g>"
  # 4. 못: 네 모서리
  nail(15, 15); nail(705, 15); nail(15, 129); nail(705, 129)
  print "</svg>"
}

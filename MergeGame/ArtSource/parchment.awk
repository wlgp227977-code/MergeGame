# 양피지(두루마리) SVG 생성기: awk -f ArtSource/parchment.awk > ArtSource/parchment.svg (시드 고정)
function r(a,b){ return a + rand()*(b-a) }
function f(v){ return sprintf("%.1f", v) }
function out(col, d){ printf "  <path fill=\"%s\" d=\"%s\"/>\n", col, d }
# 종이 가장자리: 살짝 물결치는 사각형 (x0..x1, y0..y1), 안으로 inset
function sheet(col, x0, y0, x1, y1, amp,   x, y, d) {
  d = "M" f(x0) "," f(y0)
  for (x = x0 + 24; x < x1; x += 24) d = d " L" f(x) "," f(y0 + r(-amp, amp))
  d = d " L" f(x1) "," f(y0)
  for (y = y0 + 20; y < y1; y += 20) d = d " L" f(x1 + r(-amp*0.5, amp*0.5)) "," f(y)
  d = d " L" f(x1) "," f(y1)
  for (x = x1 - 24; x > x0; x -= 24) d = d " L" f(x) "," f(y1 + r(-amp, amp))
  d = d " L" f(x0) "," f(y1)
  for (y = y1 - 20; y > y0; y -= 20) d = d " L" f(x0 + r(-amp*0.5, amp*0.5)) "," f(y)
  out(col, d " Z")
}
function blob(col, cx, cy, rx, ry, n,   i, a, d) {
  d = ""
  for (i = 0; i < n; i++) { a = 6.2832*i/n + r(-0.2,0.2)
    d = d (i ? " L" : "M") f(cx + cos(a)*rx*r(0.8,1.15)) "," f(cy + sin(a)*ry*r(0.8,1.15)) }
  out(col, d " Z")
}
# 말린 끝: 세로 원통. 외곽선 → 그늘 → 밝은 면 띠 → 아래위 말린 단면
function roll(cx,   d) {
  out("#7A5A32", "M" f(cx-17) ",14 Q" f(cx) ",6 " f(cx+17) ",14 L" f(cx+17) ",178 Q" f(cx) ",186 " f(cx-17) ",178 Z")
  out("#CDB07A", "M" f(cx-12) ",18 Q" f(cx) ",12 " f(cx+12) ",18 L" f(cx+12) ",174 Q" f(cx) ",180 " f(cx-12) ",174 Z")
  out("#EAD7A8", "M" f(cx-7) ",20 Q" f(cx-3) ",17 " f(cx+1) ",19 L" f(cx+1) ",172 Q" f(cx-3) ",175 " f(cx-7) ",172 Z")
  printf "  <ellipse cx=\"%s\" cy=\"16\" rx=\"9\" ry=\"3.5\" fill=\"#7A5A32\"/>\n", f(cx)
  printf "  <ellipse cx=\"%s\" cy=\"16\" rx=\"4\" ry=\"1.6\" fill=\"#CDB07A\"/>\n", f(cx)
}
BEGIN {
  srand(5)
  print "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 512 192\">"
  print "  <!-- 양피지 두루마리 (진행 중인 판의 최고 높이 UI용), 페인팅풍 정면. 블록·토대·나무 판과 같은 터치. 배경 투명. -->"
  print "  <!-- 색 3개만 사용, 투명도 없음 (모두 새 색, 팔레트 표 추가 필요):"
  print "       외곽선 #7A5A32 (양피지 외곽선, 양피지색과 같은 색조에서 명도만 낮춤)"
  print "       기본 면 #EAD7A8 (양피지)"
  print "       그늘   #CDB07A (양피지 얼룩·말린 끝 그늘) -->"
  print "  <!-- 가운데(글자 자리)는 비워 두고 얼룩은 가장자리에만. 찢김·균열은 그리지 않음. -->"
  print "  <!-- 종이: 외곽선 → 기본 면 -->"
  sheet("#7A5A32", 30, 22, 482, 170, 3)
  sheet("#EAD7A8", 35, 27, 477, 165, 2)
  print "  <clipPath id=\"paper\"><path d=\"M35,27 H477 V165 H35 Z\"/></clipPath>"
  print "  <g clip-path=\"url(#paper)\">"
  print "  <!-- 가장자리 얼룩: 위·아래 띠와 네 귀퉁이 -->"
  for (x = 40; x < 480; x += r(40,70)) { blob("#CDB07A", x, r(26,30), r(22,36), r(6,9), 12); blob("#CDB07A", x + r(10,30), r(162,166), r(22,36), r(6,9), 12) }
  blob("#CDB07A", 44, 50, 18, 34, 12); blob("#CDB07A", 468, 140, 18, 34, 12)
  blob("#CDB07A", 44, 140, 14, 26, 12); blob("#CDB07A", 468, 52, 14, 26, 12)
  print "  </g>"
  print "  <!-- 양 끝 말린 부분 -->"
  roll(34); roll(478)
  print "</svg>"
}

100000 constant buflen
create buf buflen allot

: read-input-line ( c-addr u1 -- u2 f )
  stdin read-line throw ;

0 value barcode                 \ current barcode char pointer
0 value barcode-length          \ current barcode length
0 value candidate-period        \ current candidate period
0 value ref-char                \ current period target character

: check-match ( c -- f )        \ does the period char match the current reference char?
  ref-char '?' = if to ref-char true else dup '?' = swap ref-char = or then ;

: barcode@ ( u -- c )
  barcode + c@ ;

: check-barcode-period ( u -- f)        \ check if the current candidate period is viable at the given offset
    dup barcode@ to ref-char
    true swap barcode-length swap do
      dup invert if leave then
      i barcode@ check-match and
    candidate-period +loop ;

: solve-barcode
  barcode-length 1+ 1 do
    i to candidate-period
    true i 0 do
      dup invert if leave then
      i check-barcode-period and
    loop
    if i leave then
  loop ;

: main
  buf to barcode
  0 begin barcode 1000 stdin read-line throw while ( u )
    dup to barcode-length
    if solve-barcode + then
    barcode barcode-length + to barcode
  repeat drop
  ." Part 1: " . cr

  barcode buf - to barcode-length
  buf to barcode
  solve-barcode
  ." Part 2: " . cr
;

main bye

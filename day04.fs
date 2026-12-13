100000 constant buflen
create buf buflen allot

: read-input-line ( c-addr u1 -- u2 f )
  stdin read-line throw ;

0 value barcode                 \ current barcode char pointer
0 value barcode-length          \ current barcode length
0 value candidate-period        \ current candidate period
0 value ref-char                \ current period target character

\ Does the given character match the current reference char?
: check-match ( c -- f )
  ref-char '?' = if
    to ref-char true
  else
    dup '?' = swap ref-char = or
  then ;

: barcode@ ( u -- c )
  barcode + c@ ;

\ Is the current candidate period a real period at the given offset?
: check-barcode-period ( u -- f )
    dup barcode@ to ref-char
    true swap barcode-length swap do
      dup invert if leave then
      i barcode@ check-match and
    candidate-period +loop ;

\ Compute the smallest period of the current barcode
: solve-barcode ( -- u )
  barcode-length ?dup 0= if 0 else
    1+ 1 do
      i to candidate-period
      true i 0 do
        dup invert if leave then
        i check-barcode-period and
      loop
      if i leave then
    loop
  then ;

: solve
  buf to barcode
  0 begin barcode 1000 read-input-line while ( u )
    to barcode-length
    solve-barcode +
    barcode barcode-length + to barcode
  repeat drop
  ." Part 1: " . cr

  barcode buf - to barcode-length
  buf to barcode
  solve-barcode
  ." Part 2: " . cr
;

solve bye

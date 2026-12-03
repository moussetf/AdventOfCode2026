require lib.fs
require sorting.fs

10000 constant buflen
create prog buflen allot
create values buflen cells allot
variable proglen

: read-input-line ( c-addr u1 -- u2 f )
  stdin read-line throw ;

: char-value ( c -- u )
    case
      'r' of 0 endof
      'o' of 1 endof
      'y' of 2 endof
      'g' of 3 endof
      'b' of 4 endof
      'v' of 5 endof
   endcase ;

: char-value-2 ( c -- u )
  dup 0= if drop 6 then ;
: cmp2 ( u1 u2  -- f )
  char-value-2 swap char-value-2 < ;

: distance ( -- u )
  0 proglen @ 0 do
    1+ dup 6 mod ( pos' pos'%6 )
    i cells values + @ ( pos' pos'%6 u )
    swap - 6 mod +
  loop ;

: solve
  prog buflen read-input-line drop proglen !
  proglen @ 0 do i prog + C@ char-value i cells values + ! loop
  ." Part 1: " distance . cr
  values proglen @  ['] cmp2 array-sort
  ." Part 2: " distance . cr ;

solve bye

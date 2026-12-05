require lib.fs
require sorting.fs

1000 constant maxnn \ The grid is at most 1000 x 1000
10000 constant maxtrees \ There are at most 10000 trees

\ Byte array holding grid data

create grid maxnn dup * allot
variable nn

: read-grid-row ( c-addr -- u2 f )
  maxnn stdin read-line throw ;

: read-grid ( -- )
  0 nn !
  grid begin dup read-grid-row while
    ?dup if dup nn ! + then
  repeat 2drop ;

: grid@ ( u1 u2 -- c )
  nn @ * + grid + c@ ;

: on-line ( u -- f )
  dup 0>= swap nn @ < and ;

: on-grid ( u1 u2 -- f )
  on-line swap on-line and ;

: #= 2dup on-grid -rot grid@ '#' = and ;

\ Array holding locations of the trees

create trees maxtrees 2* cells allot
variable ntrees 0 ntrees !

: trees@ ( u -- u1 u2 )
  2* cells trees + 2@ ;

: init-trees ( -- )
  trees nn @ 0 do nn @ 0 do
    i j #= if
      dup i j rot 2! 2 cells +
      ntrees @ 1+ ntrees !
    then
  loop loop drop ;

\ Checking for squares

: is-square {: u1 u2 u1' u2' -- f :}
  u1 u1' <
  u2 u2' = and
  u1 u2 u1' u1 - + #= and
  u1' u2' u1' u1 - + #= and ;

: is-rotated-square {: u1 u2 u1' u2' -- f :}
  u1 u1' <
  u2 u2' <= and
  u1 u2' u2 - - u2 u1' u1 - + #= and
  u1' u2' u2 - - u2' u1' u1 - + #= and ;

\ Count squares according to a predicate

variable square-predicate

: count-squares ( xt -- u )
  square-predicate !
  0 ntrees @ 0 do
    ntrees @ i do
     j trees@ i trees@ square-predicate @ execute if 1+ then
    loop
  loop ;

: solve
  read-grid init-trees
  ." Part 1: " ['] is-square count-squares . cr
  ." Part 2: " ['] is-rotated-square count-squares . cr
 ;

solve bye

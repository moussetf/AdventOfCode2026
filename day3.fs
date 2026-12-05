require lib.fs
require sorting.fs

\ The grid
1000 constant maxnn
create grid maxnn dup * allot
variable nn 0 nn !

: read-row ( c-addr -- u2 f )
  maxnn stdin read-line throw ;

: read-input ( -- )
  grid begin dup read-row while
    ?dup if nn ! then nn @ +
  repeat 2drop ;

: grid@ ( u1 u2 -- c )
  nn @ * + grid + c@ ;

: on-line ( u -- f )
  dup 0>= swap nn @ < and ;

: on-grid ( u1 u2 -- f )
  on-line swap on-line and ;

: #= 2dup on-grid -rot grid@ '#' = and ;

\ Locations of the trees
10000 constant maxtrees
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

: square {: u1 u2 u1' u2' -- f :}
  u1 u1' <
  u2 u2' = and
  u1 u2 u1' u1 - + #= and
  u1' u2' u1' u1 - + #= and
;

: rotated-square {: u1 u2 u1' u2' -- f :}
  u1 u1' <
  u2 u2' < and
  u1 u2' u2 - - u2 u1' u1 - + #= and
  u1' u2' u2 - - u2' u1' u1 - + #= and
  u1 u2 u1' u2' square or ;

: count-tree-pairs ( xt -- u )
  0 ntrees @ 0 do
    ntrees @ i do
     over j trees@ rot i trees@ rot execute if 1+ then
    loop
  loop ;

: solve
  read-input init-trees
  ." Part 1: " ['] square count-tree-pairs . cr
  ." Part 2: " ['] rotated-square count-tree-pairs . cr
 ;

solve bye

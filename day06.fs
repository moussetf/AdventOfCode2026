\ Idea for part 1: locate the corners, do a BFS, and return the id of the last
\ visited node.

4 constant max-degree
3000 constant max-vertex-id

create graph max-vertex-id max-degree * cells allot      \ Adjacency table
create degrees max-vertex-id cells allot                 \ Degree of each vertex

: degree ( u1 -- u2 ) cells degrees + @ ;

: neighbour ( u1 u2 -- u3 )
  ( Write `i v neighbour` to get the i-th neighbour of v. )
  max-degree * + cells graph + @ ;

0 value vv      \ One vertex
0 value uu      \ Another vertex

: add-uu-vv ( -- )
  vv graph uu max-degree * uu degree + cells + !
  uu graph vv max-degree * vv degree + cells + !
  uu degree 1+ uu cells degrees + !
  vv degree 1+ vv cells degrees + ! ;

\ BFS for finding the central vertex

create visited max-vertex-id cells allot
create working-set-one max-vertex-id cells allot
create working-set-two max-vertex-id cells allot

working-set-one value working-set
working-set-two value next-working-set
0 value working-set-size
0 value next-working-set-size

: swap-working-sets ( -- )
  working-set-size next-working-set-size to working-set-size to next-working-set-size
  working-set next-working-set to working-set to next-working-set ;

: visited! ( u -- ) true swap cells visited + ! ;
: visited@ ( u -- f ) cells visited + @ ;

: visit ( u -- )
  dup visited!
  next-working-set-size cells next-working-set + !
  next-working-set-size 1+ to next-working-set-size ;

: init-bfs ( -- )
  ( Initialise the working set to contain precisely the corner vertices. )
  max-vertex-id 0 do false i cells visited + ! loop
  0 to next-working-set-size
  max-vertex-id 0 do i degree 2 = if i visit then loop
  swap-working-sets ;

: bfs ( -- )
  init-bfs
  begin
    working-set-size 1 >
  while
    \ ." WS: " working-set-size 0 do i cells working-set + @ . loop cr
    \ ." Visited: " max-vertex-id 0 do i visited@ . loop cr
    0 to next-working-set-size
    working-set-size 0 do
      i cells working-set + @ to vv
      \ ." At " vv . cr
      vv degree 0 do
        i vv neighbour to uu
        uu visited@ invert if uu visit then
      loop
    loop
    swap-working-sets
  repeat
  working-set @
;

\ Parsing

: read-number ( c-addr u -- c-addr' u' n )
  0 0 2swap >number 2swap d>s  ;

: advance ( c-addr u -- c-addr' u' )
  dup if 1- swap 1+ swap then ;

1000 constant buflen
create buf buflen cells allot

: read-input-line ( c-addr u1 -- u2 f )
  buf buflen stdin read-line throw ;

: parse-line ( u -- )
  ?dup if
    buf swap read-number to vv
    begin advance dup while
      read-number to uu
      add-uu-vv
    repeat
    2drop
  then ;

: read-graph ( -- )
  max-vertex-id 0 do 0 i cells degrees + ! loop
  begin read-input-line while parse-line repeat ;

: solve
  read-graph
  \ max-vertex-id 0 do i to uu uu degree ?dup if . then loop cr
  \ max-vertex-id 0 do i to uu uu degree ?dup if uu . ." : " 0 do i uu neighbour .  loop cr then loop
  ." Part 1: " bfs . cr
;

solve bye

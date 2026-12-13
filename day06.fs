\ Part 1: locate the corners based on their degrees, do a BFS, and return the
\ ID of the last visited node.
\
\ Part 2: use the same BFS to compute the distances from the corner vertices,
\ from which one can obtain the coordinates in a grid whose origin is one of
\ the corners. Then find the transformation, and the coordinate of 2026.

3000 constant max-vertex-id     \ Maximum vertex id
47 30 constant y1 constant x1   \ Target coordinates for part 2
29 59 constant y2 constant x2
56 35 constant y3 constant x3
2026 constant queried-vertex    \ Vertex asked about in part 2

4 constant max-degree
create graph max-vertex-id max-degree * cells allot     \ Adjacency table
create degrees max-vertex-id cells allot                \ Degree of each vertex
0 value num-vertices                                    \ Number of grid vertices
0 value nn                                              \ Side length of the grid

: degree ( u1 -- u2 ) cells degrees + @ ;

: neighbour ( u1 u2 -- u3 )
  ( Write `i v neighbour` to get the i-th neighbour of v. )
  max-degree * + cells graph + @ ;

0 value vv      \ One vertex
0 value uu      \ Another vertex

: add-uu-vv-edge ( -- )
  vv graph uu max-degree * uu degree + cells + !
  uu graph vv max-degree * vv degree + cells + !
  uu degree 1+ uu cells degrees + !
  vv degree 1+ vv cells degrees + ! ;

\ Parsing the graph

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
      add-uu-vv-edge
    repeat
    2drop
  then ;

: read-graph ( -- )
  ( Parse the input and initialise all graph data. )
  max-vertex-id 0 do 0 i cells degrees + ! loop
  begin read-input-line while parse-line repeat drop
  0 max-vertex-id 0 do i degree 0> if 1+ then loop to num-vertices
  num-vertices 0 do i dup * num-vertices = if i to nn leave then loop
 ;

\ Computing distances from a fixed vertex in the graph

-1 value distances  \ Holds the distances from the vertex

create visited max-vertex-id cells allot
create working-set-one max-vertex-id cells allot
create working-set-two max-vertex-id cells allot
working-set-one value working-set
working-set-two value next-working-set
0 value working-set-size
0 value next-working-set-size
0 value current-distance

: visited! ( u -- ) true swap cells visited + ! ;
: visited@ ( u -- f ) cells visited + @ ;
: distance! ( u -- ) current-distance swap cells distances + ! ;

: visit ( u -- )
  dup visited!
  dup distance!
  next-working-set-size cells next-working-set + !
  next-working-set-size 1+ to next-working-set-size ;

: bfs-phase ( -- )
  current-distance 1+ to current-distance
  0 next-working-set-size to working-set-size to next-working-set-size
  working-set next-working-set to working-set to next-working-set ;

: init-bfs ( -- )
  0 to current-distance
  0 to working-set-size
  0 to next-working-set-size
  max-vertex-id 0 do false i cells visited + ! loop
  max-vertex-id 0 do -1 i cells distances + ! loop ;

: compute-distances ( u -- )
  init-bfs visit
  begin bfs-phase working-set-size 0> while
    working-set-size 0 do
      i cells working-set + @ to vv
      vv degree 0 do
        i vv neighbour to uu
        uu visited@ invert if uu visit then
      loop
    loop
  repeat ;

\ Operations related to the square grid structure

create corners 4 cells allot     \ Vertex IDs of the corners

: corner ( u1 -- u2 ) cells corners + @ ;

: find-corners ( -- )
  ( Compute the vertex IDs of the four grid corners. )
  0 max-vertex-id 0 do
    i degree 2 = if i over cells corners + ! 1+ then
  loop drop ;

create corner-distances max-vertex-id 4 * cells allot

: corner-distance@ ( u1 u2 -- u3 )
  max-vertex-id * + cells corner-distances + @ ;

: compute-corner-distances ( -- )
  4 0 do
    i max-vertex-id * cells corner-distances + to distances
    i corner compute-distances
  loop ;

: 4= ( u1 u2 u3 u4 -- f )
  2dup = if -rot = -rot = and else 2drop 2drop false then ;

: find-central-vertex ( -- u )
  ( Find central vertex ID based on corner distances. )
  0 max-vertex-id 0 do
    i 0 corner-distance@ 0>  if
      i 0 corner-distance@
      i 1 corner-distance@
      i 2 corner-distance@
      i 3 corner-distance@ 4= if drop i then
    then
  loop ;

: find-edge ( -- u1 u2 )
  ( Find two corners that share an edge. The returned values are indices into
    the `corners` array. )
  0 0 4 0 do
    i corner 0 corner-distance@ 1+ dup * num-vertices = if drop i then
  loop ;

0 value c1      \ One corner
0 value c2      \ Another corner, connected to the first one by an edge
create xx max-vertex-id cells allot     \ X coordinates
create yy max-vertex-id cells allot     \ Y coordinates
: xx@ ( u -- u ) cells xx + @ ;
: yy@ ( u -- u ) cells yy + @ ;

: compute-grid-coordinates ( -- )
  ( Assign consistent coordinates to each grid vertex, based on corner distances. )
  find-edge to c1 to c2
  max-vertex-id 0 do
    i degree 0> if
      i c1 corner-distance@ i c2 corner-distance@ - nn 1- + 2 / i cells yy + !
      i c1 corner-distance@ i c2 corner-distance@ + nn 1- - 2 / i cells xx + !
    then
  loop ;

: flip-grid ( -- )
  max-vertex-id 0 do
    i degree 0> if nn 1- i xx@ - i cells xx + ! then
  loop ;

: rotate-grid ( -- )
  max-vertex-id 0 do
    i degree 0> if i xx@ i yy@ i cells xx + ! i cells yy + ! then
  loop flip-grid ;

0 value dx      \ Candidate translation of the x coordinate
0 value dy      \ Candidate translation of the y coordinate

: test-part2
  ( Check whether some translation sould put vertices 1,2,3 at the desired
    coordinates and if so, output the coordinates of the queried vertex under
    that translation. )
  x1 1 xx@ - to dx
  y1 1 yy@ - to dy
  2 xx@ dx + x2 = 2 yy@ dy + y2 = and
  3 xx@ dx + x3 = 3 yy@ dy + y3 = and and if
    queried-vertex xx@ dx + 0 .r ." ,"
    queried-vertex yy@ dy + . cr
  then ;

: solve
  read-graph
  find-corners
  compute-corner-distances
  ." Part 1: " find-central-vertex . cr
  compute-grid-coordinates
  ." Part 2: " 2 0 do 4 0 do test-part2 rotate-grid loop flip-grid loop
;

solve bye

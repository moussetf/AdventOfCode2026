require sorting.fs

\ Input

100000 constant buflen
create buf buflen allot

: read-input-line ( c-addr u1 -- u2 flag )  \ the flag indicates if something was read
  stdin read-line throw over 0> and ;

: read-number ( c-addr u -- u )
  0 0 2swap >number 2drop d>s ;

1000 constant nbuckets
nbuckets array counts
nbuckets array indices

: count-is-smaller ( u1 u2 -- f ) counts @ swap counts @ swap < ;
: count-is-larger ( u1 u2 -- f ) counts @ swap counts @ swap > ;
: increment-count ( u ) dup counts @ 1+ swap counts ! ;
: index-product ( ... u1 | u2 ) 1 swap 0 do swap indices @ * loop ;

: solve
  nbuckets 0 do 0 i counts ! loop
  nbuckets 0 do i i indices ! loop

  begin buf buflen read-input-line while
    buf swap read-number increment-count
  repeat drop \ last count

  ['] indices >body nbuckets ['] count-is-larger array-sort
  ." Part 1: " 0 1 2 3 index-product . cr

  ['] indices >body nbuckets ['] count-is-smaller array-sort
  0 begin dup indices @ counts @ 0= while 1+ repeat
  ." Part 2: " dup 1+ dup 1+ 3 index-product . cr ;

solve bye

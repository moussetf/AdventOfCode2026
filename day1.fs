require sorting.fs

: get ( u a-addr -- u ) swap cells + @ ;
: set ( x u a-addr -- ) swap cells + ! ;

\ Input

10000 constant buflen
create buf buflen cells allot

: read-input-line ( c-addr u -- n flag )  \ the flag indicates if something was read
  stdin read-line throw over 0> and ;

: read-number ( c-addr u -- u )
  0 0 2swap >number 2drop d>s ;

1000 constant nbuckets
create counts nbuckets cells allot
create indices nbuckets cells allot

: count-is-smaller ( u1 u2 -- f ) counts get swap counts get swap < ;
: count-is-larger ( u1 u2 -- f ) counts get swap counts get swap > ;

: solve
  nbuckets 0 do 0 i counts set loop \ init counts
  nbuckets 0 do i dup indices set loop \ init indices

  begin buf buflen read-input-line while
    buf swap read-number ( u )
    dup counts get 1+ swap counts set
  repeat drop

  indices nbuckets ['] count-is-larger array-sort
  ." Part 1: " 0 indices get 1 indices get 2 indices get * * . cr
  indices nbuckets ['] count-is-smaller array-sort

  0 begin dup indices get counts get 0= while 1+ repeat
  dup indices get swap 1+ dup indices get swap 1+ indices get
  ." Part 2: " * * . cr

;

solve bye

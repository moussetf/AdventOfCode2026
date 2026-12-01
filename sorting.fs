require lib.fs

\ Sorting arrays

\ The quicksort implementation operates on regions ( a-addr1 a-addr2 ).

\ Regions are pairs ( a-addr1 a-addr2 ) representing all cells x satisfying
\ a-addr1 <= x < a-addr2.

: array>region ( a-addr1 u -- a-addr1 a-addr2 )
  cells over + ;

: region>array ( a-addr1 a-addr2 -- a-addr1 u )
  over - cell / ;

: region-nonempty ( a-addr1 a-addr2 -- a-addr1 a-addr2 f )
  2dup u< ;

: region-assert-nonempty ( a-addr1 a-addr2 -- a-addr1 a-addr2 )
  region-nonempty invert throw ;

: region-shrink-left ( a-addr1 a-addr2 -- a-addr1' a-addr2 )
  region-assert-nonempty >r 1 cells + r> ;

: region-shrink-right ( a-addr1 a-addr2 -- a-addr1 a-addr2' )
  region-assert-nonempty 1 cells - ;

: region-swap ( a-addr1 a-addr2 -- a-addr1 a-addr2 )
  \ swaps the contents of the region's first and last cells
  region-assert-nonempty
  2dup region-shrink-right 2dup
 ( a b x y x y ) @ swap @ ( a b x y *y *x) rot ( a b x *y *x y ) ! swap ! ( a b ) ;

: region-first ( a-addr1 a-addr2 -- x ) drop @ ;

: region-last ( a-addr1 a-addr2 -- x ) 1 cells - @ nip ;

: smaller ( xt x1 x2 -- f ) rot execute ;

: region-first-elt-in-order ( xt x a-addr1 a-addr2 -- xt x a-addr1 a-addr2 f )
   2>r 2dup 2r@ region-first ( xt x xt x x' ; R: a-addr1 a-addr2 ) smaller invert 2r> rot ;

: region-last-elt-in-order ( xt x a-addr1 a-addr2 -- xt x a-addr1 a-addr2 f )
   2>r 2dup 2r@ region-last ( xt x xt x x' ; R: a-addr1 a-addr2 ) smaller 2r> rot ;

: region-partition ( xt x a-addr1 a-addr2 -- a-addr3 )
  \ Splits the region of cells from start to end-1 into two parts; the cells
  \ before a-addr3 are at most n and the remaining cells are greater than x.
  region-assert-nonempty
  begin region-nonempty while ( xt x a-addr1 a-addr2 )
    region-last-elt-in-order if
      region-shrink-right
    else
      region-first-elt-in-order if
        region-shrink-left
      else
        region-swap
      then
    then
  repeat ( xt pivot a-addr1 a-addr2 ) drop -rot 2drop ( a-addr1 )
;

: region-sort ( xt a-addr1 a-addr2 -- )
region-nonempty if ( xt a-addr1 a-addr2 )
  2>r ( xt ; R: a-addr1 a-addr2 )
  2r@ region-first ( xt pivot ; R: a-addr1 a-addr2 )
  2dup drop ( xt pivot xt ) swap ( xt xt pivot )  2r@
  region-partition ( xt a-addr3 ; R: a-addr1 a-addr2 )
  2dup r> ( xt a-addr3 xt a-addr3 a-addr2 ; R: a-addr1 ) recurse
  r> swap ( xt a-addr1 a-addr3 ) region-swap region-shrink-right recurse ( )
else
  3drop ( )
then ;

: array-sort ( a-addr u xt -- ) -rot array>region region-sort ;

\ main program
\ 30 constant len
\ len array vector : init len 0 do randb i vector ! loop ; init
\ a' vector len ' < array-sort
\ a' vector len array-print

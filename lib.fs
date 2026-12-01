\ Stack manipulation

: 4dup {: x1 x2 x3 x4 -- x1 x2 x3 x4 x1 x2 x3 x4 :} ;
: 3dup {: x1 x2 x3 -- x1 x2 x3 x1 x2 x3 :} ;
: 3drop {: x1 x2 x3 -- :} ;

\ Random numbers

create xorshift-seed 743528801235357782 ,

: xorshift ( u -- u )
  dup 13 lshift xor dup 7 rshift xor dup 17 lshift xor ;

: randb ( -- u ) \ generate a random byte
  xorshift-seed @ xorshift dup xorshift-seed ! 256 mod
;

\ Arrays

\ Arrays are represented as pairs ( a-addr u ) of address and length.

: array create cells allot does> swap cells + ;
: array-print ( a-addr u -- ) 0 do dup i cells + @ . loop drop cr ;
: a' ( -- a-addr ) ' >body ;

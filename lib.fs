\ Stack manipulation

: 3drop {: x1 x2 x3 -- :} ;

\ Random numbers

create xorshift-seed 743528801235357782 ,

: xorshift ( u -- u )
  dup 13 lshift xor dup 7 rshift xor dup 17 lshift xor ;

: randb ( -- u )  \ generate a random byte
  xorshift-seed @ xorshift dup xorshift-seed ! 256 mod ;

\ Arrays

: array create cells allot does> swap cells + ;

: array-print ( a-addr u -- ) 0 do dup i cells + @ . loop drop cr ;

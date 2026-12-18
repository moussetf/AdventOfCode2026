100 constant buflen
create buf buflen allot         \ Used during parsing

create seed-buffer buflen allot \ "Seed: <seed>"
seed-buffer 6 + constant pwseed \ "<seed>"
0 value pwseedlen               \ Length of "<seed>"
0 value pwstart                 \ Start position of password
0 value pwlen                   \ Password length

: read-number ( c-addr u -- n )
  0 0 2swap >number 2swap d>s -rot 2drop ;

: read-input-line ( c-addr u1 -- u2 )
  stdin read-line throw invert throw ;

: parse-input ( -- )
  seed-buffer buflen read-input-line 6 - to pwseedlen
  buf buflen read-input-line 16 - buf 16 + swap read-number 1- to pwstart
  buf buflen read-input-line 17 - buf 17 + swap read-number to pwlen ;

\ Returns the length of the stream after processing the given position u, which
\ is `(u+1)*(u+2)/2 + pwseedlen`. Since this can overflow a 64-bit value we have
\ to return double-wide numbers.
: len-after ( u -- ud )
  dup 1+ swap 2 + m* 1 drshift pwseedlen s>d d+ ;

\ Returns the position whose processing produced the value at the position.
0 value binsearch-target
: phase ( u1 -- u2 )
  dup pwseedlen >= if
    dup to binsearch-target
    \ Here we need to find the smallest position u2 such that `u2 len-after` is
    \ greater than the target position.
    0 ( hi lo ) begin 2dup > while
      2dup + 2/ \ ( hi lo mid )
      dup len-after binsearch-target s>d du> if
        rot drop swap ( mid lo )
      else
        nip 1+ ( hi mid+1 )
      then
    repeat drop
  then ;

\ Returns a lower position with the same character as the given position.
0 value p
: twin ( u1 -- u2 )
  dup phase to p
  p 1- len-after d>s p 2* +  swap - ;

\ Returns the character at the position in the stream.
: find-char ( u -- c )
  dup pwseedlen < if pwseed + c@ else twin recurse then ;

: solve
   parse-input
  ." Part 1: " pwstart dup pwlen + swap do i find-char emit loop cr
  ." Part 2: " 100000000000000 pwstart + dup pwlen + swap do  i find-char emit loop cr ;

solve bye

\ Buttons are represented as execution tokens operating on single width numbers

create buttons 100 cells allot  \ Array holding the buttons
0 value num-buttons             \ Total number of buttons
0 value swap-src                \ Used by the swap button
0 value swap-target             \ Used by the swap button

: push-btn ( xt -- )
  buttons num-buttons cells + !
  num-buttons 1+ to num-buttons ;

: [X] ( u -- xt )
  noname create , latestxt does> @ swap 10 * + ;

: [*X] ( u -- xt )
  noname create , latestxt does> @ * ;

: [/X] ( u -- xt )
  noname create , latestxt does> @ / ;

: [bksp] ( -- xt )
  noname create latestxt does> drop 10 / ;

: [X->Y] ( u1 u2 -- xt )
  noname create , , latestxt does>
  dup @ '0' + to swap-target cell+ @ '0' + to swap-src
  s>d <# #s #> 2dup 0 do
    dup i + c@ swap-src = if swap-target over i + c! then
  loop drop 0 0 2swap >number 2drop d>s ;

: [oct] ( -- xt )
  noname create latestxt does>
  drop s>d 8 base ! <# #s #> decimal 0 0 2swap >number 2drop d>s ;

\ Parsing the buttons from the buffer

1000 constant buflen
create buf buflen cells allot
0 value input-length
0 value position

: parse-number ( -- u )
  0 0 position buf + input-length position - >number drop buf - to position d>s ;

: parse-char ( -- c )
  position buf + c@ position 1+ to position ;

: unparse-char ( -- )
  position 1- to position ;

: parse-btn ( -- f )         \ The flag indicates if there are more buttons to parse
  begin position input-length < dup if parse-char '[' <> and then while repeat
  position input-length = if false else
    case parse-char
      '*' of parse-number [*X] endof
      '/' of parse-number [/X] endof
      'o' of [oct] endof
      'b' of [bksp] endof
      unparse-char parse-number parse-char '-' = if
        parse-char drop parse-number [X->Y]
      else
         [X]
      then swap
    endcase
    push-btn true
  then ;

: parse-buttons ( -- )
  begin parse-btn while repeat
;

\ Reachability

10000 constant max-reachable
create reachable-one max-reachable allot
create reachable-two max-reachable allot
reachable-one value reachable           \ Array used for the current number of button presses
reachable-two value next-reachable      \ Array used for the next number of button presses

: init-reachable ( -- )
  true reachable c!
  max-reachable 1 do false reachable i + c! loop ;

\ Compute which numbers are reachable using one more button press
: compute-more-reachable ( -- )
  max-reachable 0 do
    reachable i + c@ if
      true i next-reachable + c!
      num-buttons 0 do
        true j buttons i cells + @ execute dup max-reachable < if next-reachable + c! else 2drop then
      loop
    then
  loop
  reachable next-reachable to reachable to next-reachable ;

: sum-reachable ( -- u )
  0 max-reachable 0 do reachable i + c@ if i + then loop ;

: solve
  buf buflen stdin read-line throw invert throw to input-length
  parse-buttons

  ." Part 1: "
  init-reachable
  3 0 do compute-more-reachable loop
  sum-reachable . cr

  ." Part 2: "
  init-reachable
  -1 begin sum-reachable tuck <> while compute-more-reachable repeat
  . cr
;

solve bye

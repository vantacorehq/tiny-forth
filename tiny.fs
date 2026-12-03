\ tiny-forth — Forth stack helpers + non-cryptographic demo mixer
\ Pure Forth. Zero external dependencies.
\ Run with: gforth tiny.fs

\ Stack helpers such as 2DUP, 2DROP, NIP and TUCK are standard
\ ANS Forth words supplied by the host interpreter.

\ ---------------------------------------------------------------
\ Simple 64-bit mix (SipHash-inspired, not full SipHash)
\ ---------------------------------------------------------------
VARIABLE H0  VARIABLE H1

: MIX ( x -- x' )
  DUP 13 LSHIFT XOR
  DUP 17 RSHIFT XOR
  DUP 5  LSHIFT XOR ;

: HASH-INIT ( -- )
  $736F6D6570736575 H0 !
  $646F72616E646F6D H1 ! ;

: HASH-BYTE ( c -- )
  H0 @ XOR MIX DUP H0 !
  H1 @ XOR MIX H1 ! ;

: MIX-HASH ( c-addr u -- hash )
  HASH-INIT
  0 ?DO
    DUP I + C@ HASH-BYTE
  LOOP DROP
  H0 @ H1 @ XOR ;

\ ---------------------------------------------------------------
\ Demo words
\ ---------------------------------------------------------------
: SQUARE ( n -- n² ) DUP * ;
: CUBE   ( n -- n³ ) DUP SQUARE * ;

: DEMO
  CR ." tiny-forth ready." CR
  ." 5 SQUARE = " 5 SQUARE . CR
  ." 3 CUBE   = " 3 CUBE   . CR
  S" " MIX-HASH ." hash(empty) = " . CR
  S" hello" MIX-HASH ." hash(hello) = " . CR
  S" world" MIX-HASH ." hash(world) = " . CR
;

DEMO

\ Interactive mode continues after DEMO if running under gforth

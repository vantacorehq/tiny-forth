\ Regression tests for tiny-forth. Run from the repository root:
\   gforth tests/tiny-test.fs

include ../tiny.fs

: TEST-MIX-HASH
  S" hello" MIX-HASH
  DUP S" hello" MIX-HASH = 0= ABORT" MIX-HASH is not deterministic"
  S" world" MIX-HASH = ABORT" sample inputs unexpectedly collide"
  DEPTH 0= 0= ABORT" MIX-HASH left unexpected stack data"
;

TEST-MIX-HASH
." tiny-forth tests: ok" CR

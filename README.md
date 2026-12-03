<p align="center">
  <img src="https://img.shields.io/badge/LANGUAGE-Forth-000000?style=for-the-badge" alt="Language">
  <img src="https://img.shields.io/badge/DEPENDENCIES-ZERO-333333?style=for-the-badge" alt="Deps">
  <img src="https://img.shields.io/badge/STYLE-STACK%20MACHINE-FFFFFF?style=for-the-badge" alt="Style">
</p>

# tiny-forth

**Small Forth helper script + non-cryptographic 64-bit demo mixer.**  
One source file. Zero third-party dependencies. Runs on a host Forth such as Gforth.

## Why this is hardcore

- Forth uses a data stack and reverse Polish notation instead of conventional function-call syntax.
- Uses standard ANS Forth stack words and defines a small arithmetic demo; Gforth provides the interpreter, dictionary, and stacks.
- Forth was used for NASA spacecraft software and bare-metal bootloaders.
- The helper words and demo mixer live in one self-contained source file.

## What is included

- Standard ANS Forth stack words (`2DUP`, `2DROP`, `NIP`, `TUCK`) and small arithmetic examples
- Built-in SipHash-inspired 64-bit mixer (`MIX-HASH` word); it is not SipHash and is not cryptographically secure
- Definitions can be extended in the host Forth environment

## Hash limitation

The `MIX-HASH` word is a small educational mixer only. It has no cryptographic security, collision-resistance, MAC, or password-hashing guarantees. Do not use it for authentication, signatures, key derivation, or integrity protection.

## Build, run & test

```bash
# Using gforth (or any ANS Forth)
gforth tiny.fs

gforth tests/tiny-test.fs   # regression tests

# A standalone binary requires a host Forth compiler
```

## Example session

```
: SQUARE DUP * ;
5 SQUARE .          \ prints 25

S" hello world" MIX-HASH .  \ prints a 64-bit hash
```

## Guarantees

| Property          | Guarantee                                      |
|-------------------|------------------------------------------------|
| Dependencies      | Zero (pure Forth source)                       |
| Memory model      | Explicit stacks only                           |
| Extensibility     | Runtime word definition                        |
| Size              | Single file                                    |

## License

MIT

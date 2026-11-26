<p align="center">
  <img src="https://img.shields.io/badge/LANGUAGE-Forth-000000?style=for-the-badge" alt="Language">
  <img src="https://img.shields.io/badge/DEPENDENCIES-ZERO-333333?style=for-the-badge" alt="Deps">
  <img src="https://img.shields.io/badge/STYLE-STACK%20MACHINE-FFFFFF?style=for-the-badge" alt="Style">
</p>

# tiny-forth

**Minimal Forth + cryptographic hash generator.**  
One file. Zero dependencies. You *are* the compiler.

## Why this is hardcore

- No parentheses, no classic functions — everything is reverse Polish notation.
- You manually manage the data stack and the return stack.
- Forth was used for NASA spacecraft software and bare-metal bootloaders.
- The entire system (interpreter + hash) lives in a single self-contained file.

## What is included

- Tiny interactive Forth core (stack, dictionary, basic words)
- Built-in SipHash-like 64-bit hash (`HASH` word)
- Ability to define your own words at runtime

## Build & run

```bash
# Using gforth (or any ANS Forth)
gforth tiny.fs

# Or compile to a standalone binary with some Forth systems
```

## Example session

```
: SQUARE DUP * ;
5 SQUARE .          \ prints 25

S" hello world" HASH .  \ prints a 64-bit hash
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

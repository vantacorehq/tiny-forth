<p align="center">
  <img src="https://img.shields.io/badge/LANGUAGE-Forth-000000?style=for-the-badge" alt="Language">
  <img src="https://img.shields.io/badge/DEPENDENCIES-ZERO-333333?style=for-the-badge" alt="Deps">
  <img src="https://img.shields.io/badge/STYLE-STACK%20MACHINE-FFFFFF?style=for-the-badge" alt="Style">
</p>

# tiny-forth

**Minimal Forth interpreter + non-cryptographic 64-bit demo mixer.**  
One file. Zero dependencies. You *are* the compiler.

## Why this is hardcore

- No parentheses, no classic functions — everything is reverse Polish notation.
- You manually manage the data stack and the return stack.
- Forth was used for NASA spacecraft software and bare-metal bootloaders.
- The entire system (interpreter + hash) lives in a single self-contained file.

## What is included

- Tiny interactive Forth core (stack, dictionary, basic words)
- Built-in SipHash-inspired 64-bit mixer (`HASH` word); it is not SipHash and is not cryptographically secure
- Ability to define your own words at runtime

## Hash limitation\n\nThe `HASH` word is a small educational mixer only. It has no cryptographic security, collision-resistance, MAC, or password-hashing guarantees. Do not use it for authentication, signatures, key derivation, or integrity protection.\n\n## Build & run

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

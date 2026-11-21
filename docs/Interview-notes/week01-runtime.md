# Week 1: Runtime (CLR, IL, JIT)

## From C# to CPU
C# → (Roslyn compiler, at build) → IL in a .dll → (CLR loads it at run time) → JIT compiles each method to machine code on first call → CPU runs it.

## Proof: boxing is a real IL instruction (seen in sharplab.io)
    BoxIt(int hours) => hours;
    IL_0000: ldarg.1
    IL_0001: box System.Int32     ← boxing
    IL_0006: ret

## Struct or class?
Struct only if small (~16 bytes), a single value, immutable, and rarely boxed. Otherwise a class.
# Character-shift encoder and decoder

A pair of small programs that cypher a sentence by adding 3 to every character code, then recover the original text from the encoded file.

**Course:** Óbuda University, NIK — Programming Problem Solving (PMP)

## What it does

- Reads a sentence from the console and shifts every character code by +3
- Writes the resulting codes to `titkosiras.txt`
- A second pass reads such a file and writes the decoded text to the screen and to `nyilt.txt`

## Run

```bash
dotnet run --project ConsoleApp1
```

The encoded file is created in the working directory, so pass its name back to the program when it asks for the file to decode.

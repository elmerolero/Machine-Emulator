

using ARMv6_Emulator;

Console.WriteLine("Hello, World!");

int instruction = 0;
// Arrange
unchecked { instruction = (int)0xe24dd008; }
Decoder.ExtractCondition(instruction);

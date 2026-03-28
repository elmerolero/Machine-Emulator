using ARMv6_Emulator.Models;
using FluentAssertions;

namespace ARMv6_Emulator.Tests
{
    public class DecoderTests
    {
        [Fact]
        public void Decoder_ExtractCondition_ReturnIntLowerThanSixteen()
        {
            // Arrange
            int instruction;
            unchecked { instruction = (int)0xe24dd008; }

            // Act
            var result = Decoder.ExtractCondition(instruction);

            // Assert
            result.Should().BeInRange(0, 15);
        }

        [Fact]
        public void Decoder_ExtractInstructionFormat_ReturnIntLowerThanThree()
        {
            // Arrange
            int instruction;
            unchecked { instruction = (int)0xe24dd008; }

            // Act
            var result = Decoder.ExtractInstructionFormat(instruction);

            // Assert
            result.Should().BeInRange(0, 2);
        }

        [Fact]
        public void Decoder_ExtractImmadiateFlag_ReturnBit()
        {
            // Arrange
            int instruction;
            unchecked { instruction = (int)0xe24dd008; }

            // Act
            var result = Decoder.ExtractImmediateFlag(instruction);

            // Assert
            result.Should().BeInRange(0, 1);
        }

        [Fact]
        public void Decoder_ExtractOperation_ReturnLowerThanSixteen()
        {
            // Arrange
            int instruction;
            unchecked { instruction = (int)0xe24dd008; }

            // Act
            var result = Decoder.ExtractOperation(instruction);

            // Assert
            result.Should().BeOfType<Operation>();
        }

        [Fact]
        public void Decoder_ExtractFirstOperandRegister_ReturnLowerThanSixteen()
        {
            // Arrange
            int instruction;
            unchecked { instruction = (int)0xe24dd008; }

            // Act
            var result = Decoder.ExtractFirstOperandRegister(instruction);

            // Assert
            result.Should().BeInRange(0, 15);
        }

        [Fact]
        public void Decoder_ExtractDestinationRegister_ReturnLowerThanSixteen()
        {
            // Arrange
            int instruction;
            unchecked { instruction = (int)0xe24dd008; }

            // Act
            var result = Decoder.ExtractDestinationRegister(instruction);

            // Assert
            result.Should().BeInRange(0, 15);
        }
    }
}

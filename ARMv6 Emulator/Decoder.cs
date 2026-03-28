using ARMv6_Emulator.Models;

namespace ARMv6_Emulator
{
    /*
    e    2    0    0    0    0    f    f   -> and	r0, r0, #255
    1110 0010 0000 0000 0000 0000 1111 1111   and(0) 
    ----
    e    0    2    0    4    0    0    3   -> eor	r4, r0, r3
    1110 0000 0010  0000 0100 0000 0000 0101  eor(1)
    ---
    e    2    4    d    d    0    0    8   -> sub	sp, sp, #8
    1110 0010 0100 1101 1101 0000 0000 1000   sub(2)
    ---- ---- ---- ---- ---- ---- ---- ----
    4    2    6    0    0    0    0    0   -> rsbmi	r0, r0, #0
    0100 0010 0110 0000 0000 0000 0000 0000   rsb(3) 
    ----
    e    0    8    3    3    2    0    0   -> add	r3, r3, r0, lsl #4
    1110 0000 1000 0011 0011 0010 0000 0000   add(4)
    ----
    e    3    8    0    0    0    0    3   -> orr	r0, r0, #3
    1110 0011 1000 0000 0000 0000 0000 0011   orr(12)
    ----
    e    1    8    5    5    8    0    5   -> orr	r5, r5, r5, lsl #16
    1110 0001 1000 0101 0101 1000 0000 0101
    ----
    e    3    8    0    0    2    0    1   -> orr	r0, r0, #0x10000000
    1110 0011 1000 0000 0000 0010 0000 0001
    ----
    e    1    a    0    0    0    0    6   -> mov	r0, r6
    1110 0001 1010 0000 0000 0000 0000 0110

    COND      OP S Rn   Rd
    */
    

    public class Decoder
    {
        const int ConditionMaskShift = 28;
        const int InstructionFormatShift = 26;
        const int ImmediateFlagShift = 25;
        const int OperationShift = 21;
        const int UpdateCpsrFlagsShift = 20;
        const int FirstOperandRegisterShift = 16;
        const int DestinationRegisterShift = 12;

        const int ConditionMask = 0x0F << ConditionMaskShift;                   // Condition mask
        const int InstructionFormatMask = 0x03 << InstructionFormatShift;       // Instruction format
        const int ImmediateFlagMask = 0x01 << ImmediateFlagShift;               // Immediate or register flag
        const int OperationMask = 0x0F << OperationShift;                       // Operation code
        const int FirstOperandRegisterMask = 0x0F << FirstOperandRegisterShift; // Rn - First operand register
        const int DestinationRegisterMask = 0x0F << DestinationRegisterShift;   // Rd - Destination register
        const int RegisterSecondOperandMask = 0x0F << 0;                        // Rm - Second operand register

        const int SetConditionFlagsMask = 0x01 << 20;   // Indicates if operand should update CPSR
        const int ShiftByRegisterMask = 0x01 << 4;      // Shif By Register Flag
        const int ShitfSize = 0x1F << 7;                // Shift operand (e.g. LSL #2)
        const int RegisterShiftMask = 0x0F << 8;        // Register shift operand (e.g. LSL r2)
        const int ShiftOperation = 0x06 << 5;           // Shift operation

        const int CpsrBitMask = 1 << 29;

        private Dictionary<int, Instruction> Instructions = new Dictionary<int, Instruction>();

        private static List<Operation> Operations = [
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] & regs[instruction.SecondOperand], // and
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] ^ regs[instruction.SecondOperand], // eor
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] - regs[instruction.SecondOperand], // sub
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.SecondOperand] - regs[instruction.FirstOperand], // rsb
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] + regs[instruction.SecondOperand], // add
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] + regs[instruction.SecondOperand] + ((cpsr & CpsrBitMask) >> CpsrBitMask), // adc
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] - regs[instruction.SecondOperand] - (1- ((cpsr & CpsrBitMask) >> CpsrBitMask)), // sbc
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.SecondOperand] - regs[instruction.FirstOperand] - (1- ((cpsr & CpsrBitMask) >> CpsrBitMask)), // rsc Reverse substract with carry
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand], // tst
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand], // teq
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand], // cmp
            (Instruction instruction, int[] regs, ref int cpsr) => throw new NotImplementedException(), // cmn
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] | regs[instruction.SecondOperand],    // orr
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand],          // mov
            (Instruction instruction, int[] regs, ref int cpsr) => regs[instruction.FirstOperand] & ~regs[instruction.SecondOperand],   // bic
            (Instruction instruction, int[] regs, ref int cpsr) => ~regs[instruction.FirstOperand]          // mvn
        ];

        public Instruction Decode(int instruction)
        {
            Instruction decodedInstruction;
            if (Instructions.TryGetValue(instruction, out decodedInstruction))
                return decodedInstruction;

            decodedInstruction.Condition = ExtractCondition(instruction);
            decodedInstruction.InstructionFormat = ExtractInstructionFormat(instruction);
            decodedInstruction.IsImmediate = ExtractImmediateFlag(instruction) == 1;
            decodedInstruction.Operation = ExtractOperation(instruction);
            decodedInstruction.FirstOperand = ExtractFirstOperandRegister(instruction);
            decodedInstruction.DestinationRegister = ExtractDestinationRegister(instruction);
            
            decodedInstruction.SecondOperand = instruction & RegisterSecondOperandMask;
            

            Instructions.Add(instruction, decodedInstruction);

            return decodedInstruction;
        }

        public static int ExtractCondition(int instruction)
        {
            return (int)((uint)(instruction & ConditionMask) >> ConditionMaskShift);
        }

        public static int ExtractInstructionFormat(int instruction)
        {
            return (int)((uint)(instruction & InstructionFormatMask) >> InstructionFormatShift);
        }

        public static int ExtractImmediateFlag(int instruction)
        {
            return (int)((uint)(instruction & ImmediateFlagMask) >> ImmediateFlagShift);
        }

        public static Operation ExtractOperation(int instruction)
        {
            var codeIndex = (int)((uint)(instruction & OperationMask) >> OperationShift);
            return Operations[codeIndex];
        }

        public static int ExtractFirstOperandRegister(int instruction)
        {
            return (int)((uint)(instruction & FirstOperandRegisterMask) >> FirstOperandRegisterShift);
        }

        public static int ExtractDestinationRegister(int instruction)
        {
            return (int)((uint)(instruction & DestinationRegisterMask) >> DestinationRegisterShift);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARMv6_Emulator.Models
{
    public delegate int Operation(Instruction instruction, int[] regs, ref int cpsr);

    public struct Instruction
    {
        public int Condition;
        public int InstructionFormat;
        public bool IsImmediate;
        public int DestinationRegister;
        public int FirstOperand;
        public int SecondOperand;
        public bool IncludesShifting;
        public Operation ShiftOperation;
        public Operation Operation;
    }
}

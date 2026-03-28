namespace ARMv6_Emulator
{
    public class Machine
    {
        enum RegisterNames { r0, r1, r2, r3, r4, r5, r6, r7, r8, r9, r10, r11, r12, sp, lr, pc };
        private int[] Registers = new int[15];
        private int Cpsr = 0;

        private Decoder Decoder;

    }
}

namespace PsigenVision.TagMasking
{
    public static class BitOperations
    {
        /// <summary>
        /// Fast trailing-zero count for 8-bit values.
        /// Equivalent to BitOperations.TrailingZeroCount(byte).
        /// </summary>
        public static int TrailingZeroCount(byte value)
        {
            if (value == 0)
                return 8; // For completeness; shouldn't happen due to earlier validation.

            int count = 0;

            // Unrolled bit-test for maximum speed (no loops, branch-predictable).
            if ((value & 0x01) != 0) return 0;
            if ((value & 0x02) != 0) return 1;
            if ((value & 0x04) != 0) return 2;
            if ((value & 0x08) != 0) return 3;
            if ((value & 0x10) != 0) return 4;
            if ((value & 0x20) != 0) return 5;
            if ((value & 0x40) != 0) return 6;
            return 7;
        }
        
        /// <summary>
        /// Fast trailing-zero count for 32-bit integers.
        /// Equivalent to BitOperations.TrailingZeroCount(int).
        /// </summary>
        public static int TrailingZeroCount(int value)
        {
            if (value == 0)
                return 32;

            int count = 0;

            // Unrolled bit-test for maximum speed.
            // This avoids loops and is branch-predictable.
            if ((value & 0x00000001) != 0) return 0;
            if ((value & 0x00000002) != 0) return 1;
            if ((value & 0x00000004) != 0) return 2;
            if ((value & 0x00000008) != 0) return 3;
            if ((value & 0x00000010) != 0) return 4;
            if ((value & 0x00000020) != 0) return 5;
            if ((value & 0x00000040) != 0) return 6;
            if ((value & 0x00000080) != 0) return 7;

            if ((value & 0x00000100) != 0) return 8;
            if ((value & 0x00000200) != 0) return 9;
            if ((value & 0x00000400) != 0) return 10;
            if ((value & 0x00000800) != 0) return 11;
            if ((value & 0x00001000) != 0) return 12;
            if ((value & 0x00002000) != 0) return 13;
            if ((value & 0x00004000) != 0) return 14;
            if ((value & 0x00008000) != 0) return 15;

            if ((value & 0x00010000) != 0) return 16;
            if ((value & 0x00020000) != 0) return 17;
            if ((value & 0x00040000) != 0) return 18;
            if ((value & 0x00080000) != 0) return 19;
            if ((value & 0x00100000) != 0) return 20;
            if ((value & 0x00200000) != 0) return 21;
            if ((value & 0x00400000) != 0) return 22;
            if ((value & 0x00800000) != 0) return 23;

            if ((value & 0x01000000) != 0) return 24;
            if ((value & 0x02000000) != 0) return 25;
            if ((value & 0x04000000) != 0) return 26;
            if ((value & 0x08000000) != 0) return 27;
            if ((value & 0x10000000) != 0) return 28;
            if ((value & 0x20000000) != 0) return 29;
            if ((value & 0x40000000) != 0) return 30;

            return 31;
        }
    }
}
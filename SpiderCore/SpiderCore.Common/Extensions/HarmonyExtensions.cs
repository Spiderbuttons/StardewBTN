using HarmonyLib;

namespace SpiderCore.Common.Extensions
{
    public static class HarmonyExtensions
    {
        public static bool IsEquivalent(this CodeInstruction lhs, CodeInstruction rhs)
        {
            if (lhs.opcode != rhs.opcode)
                return false;

            if (lhs.operand == null && rhs.operand == null)
                return true;

            if (lhs.operand == null || rhs.operand == null)
                return false;

            return lhs.operand.Equals(rhs.operand);
        }
    }
}
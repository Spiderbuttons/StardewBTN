using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using HarmonyLib;
using SpiderCore.Common.Extensions;
using StardewModdingAPI;
// ReSharper disable MemberCanBePrivate.Global

namespace SpiderCore.Common.Logging
{
    public static class Log
    {
        // ReSharper disable once FieldCanBeMadeReadOnly.Global
        internal static IMonitor Monitor = null!;

        private static bool ShouldLogType<T>()
        {
            // ReSharper disable once ConvertIfStatementToReturnStatement
            if (typeof(T) == typeof(string) || typeof(T) == typeof(CodeInstruction))
                return false;

            return true;
        }
    
        [Conditional("DEBUG")]
        public static void Debug<T>(T message) => Monitor.Log(
            $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
            LogLevel.Debug);

        public static void Error<T>(T message) => Monitor.Log(
            $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
            LogLevel.Error);

        public static void Warn<T>(T message) => Monitor.Log(
            $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
            LogLevel.Warn);

        public static void Info<T>(T message) => Monitor.Log(
            $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
            LogLevel.Info);

        public static void Trace<T>(T message) => Monitor.Log(
            $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
            // ReSharper disable once RedundantArgumentDefaultValue
            LogLevel.Trace);

        public static void Alert<T>(T message) => Monitor.Log(
            $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
            LogLevel.Alert);

        public static void Success<T>(T message)
        {
            try
            {
                Monitor.Log(
                    $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
                    (LogLevel)7);
            }
            catch (Exception e)
            {
                Trace($"Failed to log success message: {e.Message}");
                Info(message);
            }
        }
        
        public static void Critical<T>(T message)
        {
            try
            {
                Monitor.Log(
                    $"{(ShouldLogType<T>() ? "[" + message?.GetType() + "] " : string.Empty)}{message?.ToString() ?? string.Empty}",
                    (LogLevel)6);
            }
            catch (Exception e)
            {
                Trace($"Failed to log critical message: {e.Message}");
                Error(message);
            }
        }

        [Conditional("DEBUG")]
        public static void Instructions(IEnumerable<CodeInstruction> newCode, IEnumerable<CodeInstruction> oldCode)
        {
            var oldList = oldCode.ToList();
            var newList = newCode.ToList();
            
            int oldListIndex = 0;
            for (int newListIndex = 0; newListIndex < newList.Count; newListIndex++)
            {
                var newInstruction = newList[newListIndex];
                var oldInstruction = oldList.ElementAtOrDefault(oldListIndex);
                if (oldInstruction is null)
                {
                    Success($"{newInstruction.opcode} {newInstruction.operand}");
                    continue;
                }

                if (!newInstruction.IsEquivalent(oldInstruction))
                {
                    Success($"{newInstruction.opcode} {newInstruction.operand}");

                    if (oldListIndex + 1 >= oldList.Count || newList.ElementAtOrDefault(newListIndex + 1) is not { } nextInstruction)
                        continue;

                    var nextOldInstructionIndex = oldList.FindIndex(oldListIndex + 1, i => i.IsEquivalent(nextInstruction));
                    if (nextOldInstructionIndex != -1)
                    {
                        oldListIndex = nextOldInstructionIndex;
                    }

                    continue;
                }

                Debug($"{newInstruction.opcode} {newInstruction.operand}");
                oldListIndex++;
            }
        }

        [Conditional("DEBUG")]
        public static void Instruction(CodeInstruction code)
        {
            Debug(code);
        }

        [Conditional("DEBUG")]
        public static void LogEach(this IEnumerable? enumerable, int depth = 0)
        {
            if (enumerable is null)
            {
                Warn("Enumerable is null");
                return;
            }

            foreach (var item in enumerable)
            {
                if (item is KeyValuePair<string, object> kvp)
                {
                    if (kvp.Value is IEnumerable innerEnumerable and not string)
                    {
                        Debug($"{new string(' ', depth * 2)}{kvp.Key}:");
                        innerEnumerable.LogEach(depth + 1);
                    }
                    else Debug($"{new string(' ', depth * 2)}{kvp.Key}: {kvp.Value}");
                }
                else Debug($"{new string(' ', depth * 2)}{item}");
            }
        }
    }
}
// SPDX-FileCopyrightText: 2025 Erin Catto
// SPDX-FileCopyrightText: 2025 Ikpil Choi(ikpil@naver.com)
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Box3D.NET
{
    public static class B3Diagnostics
    {
        /// <summary>
        /// Used to prevent the compiler from warning about unused variables
        /// </summary>
        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1>(in T1 a)
        {
            // ...
        }

        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1, T2>(in T1 a, in T2 b)
        {
            // ...
        }
        
        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1, T2>(in Span<T1> a, in T2 b)
        {
            // ...
        }

        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1, T2, T3>(in T1 a, in T2 b, in T3 c)
        {
            // ...
        }

        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1, T2, T3, T4>(in T1 a, in T2 b, in T3 c, in T4 d)
        {
            // ...
        }

        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1, T2, T3, T4, T5>(in T1 a, in T2 b, in T3 c, in T4 d, in T5 e)
        {
            // ...
        }

        [Conditional("DEBUG")]
        public static void B3_UNUSED<T1, T2, T3, T4, T5, T6>(in T1 a, in T2 b, in T3 c, in T4 d, in T5 e, in T6 f)
        {
            // ...
        }

        [Conditional("DEBUG")]
        [Conditional("B3_ENABLE_ASSERT")]
        public static void B3_ASSERT(bool condition, [CallerArgumentExpression("condition")] string message = "", [CallerFilePath] string fileName = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        {
            if (condition)
                return;

            string conditionText = string.IsNullOrEmpty(message) ? memberName : message;
            int result = b3InternalAssert(conditionText, fileName, lineNumber);
            if (result != 0)
            {
                // A managed exception is the portable equivalent of the native debugger breakpoint.
                throw new InvalidOperationException($"{conditionText} {memberName}() {fileName}:{lineNumber}");
            }
        }

        /// <summary>
        /// Used to validate API inputs. Returns false if the input is rejected, so the caller can return.
        /// </summary>
        public static bool B3_CHECK_INPUT(bool condition, [CallerArgumentExpression("condition")] string message = "", [CallerFilePath] string fileName = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        {
            if (condition)
            {
                return true;
            }

            b3Log($"invalid input: {message} in {memberName}\n");
            B3_ASSERT(condition, message, fileName, lineNumber, memberName);
            return false;
        }

        [Conditional("DEBUG")]
        [Conditional("BOX3D_VALIDATE")]
        public static void B3_VALIDATE(bool condition, string message = "", [CallerFilePath] string fileName = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string memberName = "")
        {
            if (condition)
                return;

            throw new InvalidOperationException($"{message} {memberName}() {fileName}:{lineNumber}");
        }

        public static int b3DefaultAssertFcn(string condition, string fileName, int lineNumber)
        {
            Console.Error.Write($"BOX3D ASSERTION: {condition}, {fileName}, line {lineNumber}\n");
            Console.Error.Flush();

            // return non-zero to break to debugger
            return 1;
        }

        private static b3AssertFcn _b3AssertCallbackHandler = b3DefaultAssertFcn;

        /// <summary>
        /// Override the default assert function
        /// @param assertFcn a non-null assert callback
        /// </summary>
        public static void b3SetAssertFcn(b3AssertFcn assertFcn)
        {
            B3_ASSERT(assertFcn != null);
            _b3AssertCallbackHandler = assertFcn;
        }

        public static int b3InternalAssert(string condition, string fileName, int lineNumber)
        {
            return _b3AssertCallbackHandler(condition, fileName, lineNumber);
        }

        public static void b3DefaultLogFcn(string message)
        {
            Console.WriteLine($"Box3D: {message}");
        }

        private static b3LogFcn _b3LogCallbackHandler = b3DefaultLogFcn;

        /// <summary>
        /// Override the default log function
        /// @param logFcn a non-null log callback
        /// </summary>
        public static void b3SetLogFcn(b3LogFcn logFcn)
        {
            B3_ASSERT(logFcn != null);
            _b3LogCallbackHandler = logFcn;
        }

        public static void b3Log(string format)
        {
            _b3LogCallbackHandler.Invoke(format);
        }
    }
}

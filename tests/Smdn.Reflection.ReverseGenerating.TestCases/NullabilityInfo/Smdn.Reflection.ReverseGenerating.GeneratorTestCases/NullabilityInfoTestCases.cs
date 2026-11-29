// SPDX-FileCopyrightText: 2026 smdn <smdn@smdn.jp>
// SPDX-License-Identifier: MIT
namespace Smdn.Reflection.ReverseGenerating.GeneratorTestCases;

public static class NullabilityInfoTestCases {
#if !SYSTEM_REFLECTION_NULLABILITYINFOCONTEXT
#error "This assembly is targeting .NET 6.0 or later that supports NullabilityInfoContext."
#endif
}

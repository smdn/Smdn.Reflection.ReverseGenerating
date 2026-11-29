// SPDX-FileCopyrightText: 2020 smdn <smdn@smdn.jp>
// SPDX-License-Identifier: MIT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

namespace Smdn.Reflection.ReverseGenerating;

public partial class CSharpFormatterTests {
  private static IEnumerable<TestCaseData<Type, bool, string[]>>
  YieldTestCaseData_ToNamespaceList_WithTranslateLanguagePrimitiveTypes()
  {
    foreach (var translateLanguagePrimitiveTypes in new[] { true, false }) {
      yield return TestCaseData.Create(typeof(void), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(object), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(byte), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(sbyte), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(ushort), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(short), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(uint), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(int), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(ulong), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(long), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(float), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(double), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(decimal), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(char), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(string), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(bool), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(int?), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(int[]), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof(int*), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof((int, int)), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof((int, Guid)), translateLanguagePrimitiveTypes, new[] { "System" });
      yield return TestCaseData.Create(typeof((int, int, int)), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new string[0] : new[] { "System" });
      yield return TestCaseData.Create(typeof((int, Guid, Guid)), translateLanguagePrimitiveTypes, new[] { "System" });
      yield return TestCaseData.Create(typeof((int, int, List<int>)), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new[] { "System.Collections.Generic" } : new[] { "System", "System.Collections.Generic" });
      yield return TestCaseData.Create(typeof((int, int, ValueTuple<List<Assembly>>)), translateLanguagePrimitiveTypes, new[] { "System", "System.Collections.Generic", "System.Reflection" });
      yield return TestCaseData.Create(typeof(Tuple<int, int, List<int>>), translateLanguagePrimitiveTypes, new[] { "System", "System.Collections.Generic" });
      yield return TestCaseData.Create(typeof(Tuple<int, int, ValueTuple<List<Assembly>>>), translateLanguagePrimitiveTypes, new[] { "System", "System.Collections.Generic", "System.Reflection" });
      yield return TestCaseData.Create(typeof(ValueTuple<>), translateLanguagePrimitiveTypes, new[] { "System" });
      yield return TestCaseData.Create(typeof(ValueTuple<int>), translateLanguagePrimitiveTypes, new[] { "System" });
      yield return TestCaseData.Create(typeof(ValueTuple<List<int>>), translateLanguagePrimitiveTypes, new[] { "System", "System.Collections.Generic" });
      yield return TestCaseData.Create(typeof(Guid), translateLanguagePrimitiveTypes, new[] { "System" });
      yield return TestCaseData.Create(typeof(Guid?), translateLanguagePrimitiveTypes, new[] { "System" });
      yield return TestCaseData.Create(typeof(List<>), translateLanguagePrimitiveTypes, new[] { "System.Collections.Generic" });
      yield return TestCaseData.Create(typeof(List<int>), translateLanguagePrimitiveTypes, translateLanguagePrimitiveTypes ? new[] { "System.Collections.Generic" } : new[] { "System", "System.Collections.Generic" });
      yield return TestCaseData.Create(typeof(List<Guid>), translateLanguagePrimitiveTypes, new[] { "System", "System.Collections.Generic" });
    }
  }

  private static IEnumerable<TestCaseData<Type, string[]>> YieldTestCaseData_ToNamespaceList()
  {
    foreach (var testCaseData in YieldTestCaseData_ToNamespaceList_WithTranslateLanguagePrimitiveTypes()) {
      if ((bool)testCaseData.Arguments[1]!) // select test cases where translateLanguagePrimitiveTypes = true
        yield return TestCaseData.Create((Type)testCaseData.Arguments[0], (string[])testCaseData.Arguments[2]);
    }
  }

  [TestCaseSource(nameof(YieldTestCaseData_ToNamespaceList))]
  public void ToNamespaceList(Type type, string[] expected)
    => Assert.That(
      CSharpFormatter.ToNamespaceList(type).Distinct(),
      Is.EquivalentTo(expected)
    );

  [TestCaseSource(nameof(YieldTestCaseData_ToNamespaceList_WithTranslateLanguagePrimitiveTypes))]
  public void ToNamespaceList_WithTranslateLanguagePrimitiveTypes(Type type, bool translateLanguagePrimitiveTypes, string[] expected)
    => Assert.That(
      CSharpFormatter.ToNamespaceList(type, translateLanguagePrimitiveTypes).Distinct(),
      Is.EquivalentTo(expected)
    );
}

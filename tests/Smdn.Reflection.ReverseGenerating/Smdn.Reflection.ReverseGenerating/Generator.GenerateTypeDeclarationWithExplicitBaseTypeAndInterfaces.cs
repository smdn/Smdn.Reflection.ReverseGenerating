// SPDX-FileCopyrightText: 2020 smdn <smdn@smdn.jp>
// SPDX-License-Identifier: MIT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using NUnit.Framework;

using Smdn.Reflection.ReverseGenerating.GeneratorTestCases;

namespace Smdn.Reflection.ReverseGenerating;

partial class GeneratorTests {
  [Test]
  public void GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces_ArgumentOptionsNull()
    => Assert.That(() => Generator.GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces(t: typeof(int), null, options: null!), Throws.ArgumentNullException);

  [Test]
  public void GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces_ArgumentTypeNull()
    => Assert.That(() => Generator.GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces(t: null!, null, options: new()), Throws.ArgumentNullException);

  [TestCase(typeof(List<int>))]
  [TestCase(typeof(IEnumerable<int>))]
  [TestCase(typeof(Action<int>))]
  [TestCase(typeof(int?))]
  [TestCase(typeof((int, int)))]
  public void GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces_ArgumentTypeIsConstructedGenericType(Type type)
    => Assert.That(() => Generator.GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces(t: type, null, options: new()), Throws.ArgumentException);

  private static IEnumerable<TestCaseData<TypeDeclarationWithExplicitBaseTypeAndInterfacesTestCaseAttribute, Type>>
  YieldTestCaseData_GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces()
    => GetTestCaseTypes()
      .SelectMany(
        t => t.GetCustomAttributes<TypeDeclarationWithExplicitBaseTypeAndInterfacesTestCaseAttribute>().Select(
          a => TestCaseData.Create(a, t)
        )
      );

  [TestCaseSource(nameof(YieldTestCaseData_GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces))]
  public void GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces(
    TypeDeclarationWithExplicitBaseTypeAndInterfacesTestCaseAttribute attrTestCase,
    Type type
  )
  {
    type.GetCustomAttribute<SkipTestCaseAttribute>()?.Throw();

    var options = GetGeneratorOptions(attrTestCase);

    options.AttributeDeclaration.TypeFilter ??= static (_, _) => false;

    Assert.That(
      string.Join(
        "\n",
        Generator.GenerateTypeDeclarationWithExplicitBaseTypeAndInterfaces(
          type,
          null,
          options
        )
      ),
      Is.EqualTo((attrTestCase.Expected ?? string.Empty).Replace("\r\n", "\n")),
      message: $"{attrTestCase.SourceLocation} ({type.FullName})"
    );
  }
}

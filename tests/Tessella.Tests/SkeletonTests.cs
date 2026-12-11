// SPDX-License-Identifier: GPL-3.0-or-later

using System.Reflection;
using System.Text.RegularExpressions;

namespace Tessella.Tests;

/// <summary>
/// 뼈대 확인용 — 테스트 프로젝트가 앱 프로젝트를 참조하고 실제로 테스트가 실행되는지 본다
/// ("0개 실행·성공" 착시 방지).
/// </summary>
public class SkeletonTests
{
    [Fact]
    public void App_assembly_is_referenced()
    {
        Assert.Equal(Program.AppName, typeof(Program).Assembly.GetName().Name);
    }

    /// <summary>
    /// 버전은 네 자리 규칙(docs/portable-design.md 11절). csproj 의 Version 이 세 자리로 바뀌면
    /// InformationalVersion 도 세 자리가 되어 여기서 잡힌다.
    /// </summary>
    [Fact]
    public void App_version_has_four_parts()
    {
        var informational = typeof(Program).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        Assert.NotNull(informational);
        Assert.Matches(new Regex(@"^\d+\.\d+\.\d+\.\d+$"), informational);
    }
}

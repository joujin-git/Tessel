// SPDX-License-Identifier: GPL-3.0-or-later

namespace Tessella;

/// <summary>
/// 진입점. 뼈대 단계에서는 실행하자마자 종료한다 — 프로젝트 설정(NativeAOT, manifest, CsWin32)이
/// 맞는지만 확인하는 단계다. 단일 실행·트레이·설정은 P1 다음 작업에서 붙인다 (docs/roadmap.md).
/// </summary>
internal static class Program
{
    /// <summary>앱 이름. 창 클래스 이름·로그·mutex 이름의 바탕이 된다.</summary>
    internal const string AppName = "Tessella";

    [STAThread]
    private static int Main() => 0;
}

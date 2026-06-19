using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ATech.Ring.Vsix
{
    [VisualStudioContribution]
    internal sealed class RingWindowCommand : Command
    {
        public override CommandConfiguration CommandConfiguration => new("%RingWindowCommand.DisplayName%")
        {
            Placements = [CommandPlacement.KnownPlacements.ViewOtherWindowsMenu],
        };

        public override async Task ExecuteCommandAsync(IClientContext context, CancellationToken ct)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(ct);
            var uiShell = Package.GetGlobalService(typeof(SVsUIShell)) as IVsUIShell;
            if (uiShell == null) return;
            var guid = typeof(RingWindow).GUID;
            uiShell.FindToolWindow(
                (uint)(__VSFINDTOOLWIN.FTW_fForceCreate | __VSFINDTOOLWIN.FTW_fFindFirst),
                ref guid,
                out var frame);
            frame?.Show();
        }
    }
}

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Task = System.Threading.Tasks.Task;

namespace ATech.Ring.Vsix
{
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [ProvideToolWindow(typeof(RingWindow))]
    [Guid(PackageGuidString)]
    public sealed class RingWindowPackage : AsyncPackage
    {
        public const string PackageGuidString = "62f7944c-eae3-4915-b779-0f815f487ce1";
        private RingWindowControl? _control;
        private CancellationTokenSource? _cts;

        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
        }

        public override IVsAsyncToolWindowFactory GetAsyncToolWindowFactory(Guid toolWindowType)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            return toolWindowType == typeof(RingWindow).GUID ? this : base.GetAsyncToolWindowFactory(toolWindowType);
        }

        protected override async Task<object> InitializeToolWindowAsync(Type toolWindowType, int id, CancellationToken cancellationToken)
        {
            _control = new RingWindowControl();
            _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            await _control.InitializeAsync(GetServiceAsync, _cts.Token);
            return _control;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _cts?.Cancel();
                _cts?.Dispose();
                ThreadHelper.JoinableTaskFactory.Run(async delegate
                {
                    try { await (_control?.DestroyAsync() ?? Task.CompletedTask); }
                    catch (OperationCanceledException) { }
                    catch (Exception ex) { MessageBox.Show($"Error: {ex}"); }
                });
            }
            base.Dispose(disposing);
        }
    }
}

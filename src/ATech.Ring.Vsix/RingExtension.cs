using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.Extensibility;

namespace ATech.Ring.Vsix
{
    [VisualStudioContribution]
    internal sealed class RingExtension : Extension
    {
        public override ExtensionConfiguration ExtensionConfiguration => new()
        {
            RequiresInProcessHosting = true,
        };

        protected override void InitializeServices(IServiceCollection services)
        {
            base.InitializeServices(services);
        }
    }
}

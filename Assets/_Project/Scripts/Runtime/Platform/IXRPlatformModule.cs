namespace Scentra.PanelesVR.Platform
{
    public interface IXRPlatformModule
    {
        string ModuleId { get; }
        XRIndustryDomain Domain { get; }
        void Initialize(XRPlatformContext context);
        void Shutdown();
    }
}

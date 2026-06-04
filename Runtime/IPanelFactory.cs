namespace Pond
{
    public interface IPanelFactory
    {
        IPanel CreatePanel<T>()
            where T : IPanel;

        void DestroyPanel(IPanel panel);
    }
}

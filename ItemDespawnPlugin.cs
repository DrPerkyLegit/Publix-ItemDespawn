using Nitrox_PublixExtension.Core;
using Nitrox_PublixExtension.Core.Plugin;
using Nitrox_PublixExtension.Core.Plugin.Attributes;
using NitroxModel.Logger;
using Publix_ItemDespawnPlugin.EventListeners;

namespace Publix_ItemDespawnPlugin
{
    [PluginInfo("dev.drperky.itemdespawn", "Item Despawn", "0.1", "1.0.2")]
    [PluginDescription("Makes Dropped Items Despawn After A While")] //Description isnt used at the time of writing this, so its optional
    public class ItemDespawnPlugin : BasePlugin
    {
        public override void OnEnable()
        {
            Publix.getEventManager().Register(this, new ItemWatcherEventListener(this));
        }
        public override void OnDisable()
        {

        }
    }
}

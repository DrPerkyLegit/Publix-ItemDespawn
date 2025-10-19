using Nitrox_PublixExtension.Core.Events;
using Nitrox_PublixExtension.Core.Events.Attributes;
using Nitrox_PublixExtension.Core.Events.Base;
using NitroxModel.DataStructures.GameLogic;
using NitroxModel.Logger;
using NitroxServer.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Publix_ItemDespawnPlugin.EventListeners
{
    public class ItemWatcherEventListener : EventListener
    {
        public ItemDespawnPlugin plugin;
        public ItemWatcherEventListener(ItemDespawnPlugin plugin) 
        {
            this.plugin = plugin;
        }

        /*[ListenerMethod(ListenerType.ServerEvent)]
        public void ItemDropEvent(Event ev, INitroxConnection connection, NitroxModel.Packets.SimulationOwnershipChange packet)
        {
            plugin.GetLogger().Info($"Example Event Log: {packet.Text}");
        }*/

        [ListenerMethod(ListenerType.PacketEvent)]
        public void OnClientSpawnedEntity(Event ev, INitroxConnection connection, NitroxModel.Packets.EntitySpawnedByClient packet)
        {
            //packet.Entity.TechType

            //if entity is type of WorldEntity, not subclass check use direct type cause of stuff like VehicleEntity, should have whitelist and blacklist support in config
            plugin.GetLogger().Info($"Client Spawned Entity: {packet.Entity.ToString()}");
        }
    }
}

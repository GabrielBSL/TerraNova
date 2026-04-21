using TNova.Gameplay.Player;

namespace TNova.Gameplay.Environment
{
    public class Attachment : Item
    {
        public override void GetAddedToPlayer(PlayerInteractionHandler player)
        {
            base.GetAddedToPlayer(player);

            if (player.TryGetComponent(out PlayerInventory playerInventory))
            {
                playerInventory.AddAttachment(this);
            }
        }

        public override ItemType GetItemType()
        {
            return ItemType.attachment;
        }
    }
}
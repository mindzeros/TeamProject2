using System.Collections.Generic;

namespace KDH.Scripts.Systems.Data
{
    public class PlayerData
    {
        public int credit;
        public int currentDay;
        public int life;

        public Dictionary<int, int> ItemDict { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, int> MailITemDict = new Dictionary<int, int>();
        public Dictionary<int, int> DeliveryItemDict = new Dictionary<int, int>();
        public HashSet<int> CurrentStoreItemSet = new HashSet<int>();
    }
}

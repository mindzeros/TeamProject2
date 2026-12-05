using System.Collections.Generic;

namespace KDH.Scripts.Systems
{
    public class ItemData
    {
        public Dictionary<int, int> ItemDict { get; set; } = new Dictionary<int, int>();
        public Dictionary<int, int> MailItemDict = new Dictionary<int, int>();
        public Dictionary<int, int> DeliveryItemDict = new Dictionary<int, int>();
        public int credit = 0;
        public int life = 3;
    }
}
